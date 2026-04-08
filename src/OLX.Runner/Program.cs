using HtmlAgilityPack;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using OLX.Core.Entities;
using OLX.Core.Enums;
using OLX.Core.Interfaces;
using OLX.Data.Context;
using OLX.Data.Extensions;
using OLX.Parser.Http;
using OLX.Parser.Services;

// __ Paths __
var logsDir = Environment.GetEnvironmentVariable("OLX_LOGS_DIR")
    ?? Path.Combine(FindSolutionRoot(AppContext.BaseDirectory), "logs");

static string FindSolutionRoot(string startDir)
{
    var dir = new DirectoryInfo(startDir);
    while (dir is not null)
    {
        if (dir.GetFiles("*.slnx").Length > 0 || dir.GetFiles("*.sln").Length > 0)
            return dir.FullName;
        dir = dir.Parent;
    }
    return startDir;
}

Directory.CreateDirectory(logsDir);

var timestamp = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");
var logFile   = Path.Combine(logsDir, $"scraper_{timestamp}.log");

// __ Config __
var startUrls = (Environment.GetEnvironmentVariable("OLX_START_URLS")
    ?? "https://www.olx.ua/uk/nedvizhimost/kvartiry/ivano-frankovsk/?currency=UAH")
    .Split(';', StringSplitOptions.RemoveEmptyEntries);

var maxPages = int.TryParse(Environment.GetEnvironmentVariable("OLX_MAX_PAGES"), out var mp) ? mp : 3;

var connStr = Environment.GetEnvironmentVariable("ConnectionStrings__OlxDatabase")
    ?? "Server=(localdb)\\mssqllocaldb;Database=OlxDb;Trusted_Connection=True;";

// __ Logging __
using var loggerFactory = LoggerFactory.Create(b =>
{
    b.SetMinimumLevel(LogLevel.Debug);
    b.AddSimpleConsole(o => { o.TimestampFormat = "[HH:mm:ss] "; o.SingleLine = true; });
    b.AddFile(logFile, LogLevel.Debug);
    // Suppress verbose EF Core SQL logging
    b.AddFilter("Microsoft.EntityFrameworkCore", LogLevel.Warning);
});

var logger = loggerFactory.CreateLogger("Runner");

// __ DI __
var services = new ServiceCollection();
services.AddSingleton<ILoggerFactory>(loggerFactory);
services.AddLogging();
services.AddOlxData(connStr);

await using var sp = services.BuildServiceProvider();

logger.LogInformation("=== OLX Scraper Runner ===");
logger.LogInformation("Log file   : {Path}", logFile);
logger.LogInformation("Start URLs : {Urls}", string.Join(", ", startUrls));
logger.LogInformation("Max pages  : {Max}", maxPages);
logger.LogInformation("Database   : {Db}", connStr[..Math.Min(60, connStr.Length)]);

// __ Ensure DB is up-to-date __
await using (var scope = sp.CreateAsyncScope())
{
    var ctx = scope.ServiceProvider.GetRequiredService<OlxDbContext>();
    await ctx.Database.MigrateAsync();
    logger.LogInformation("Database migrated/up-to-date");
}

// __ HTTP + Parser __
var handler = new HttpClientHandler { AllowAutoRedirect = true, MaxAutomaticRedirections = 5 };
var httpClient = new HttpClient(handler) { Timeout = TimeSpan.FromSeconds(30) };
httpClient.DefaultRequestHeaders.Add("User-Agent",
    "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 " +
    "(KHTML, like Gecko) Chrome/124.0.0.0 Safari/537.36");
httpClient.DefaultRequestHeaders.Add("Accept-Language", "uk-UA,uk;q=0.9,en;q=0.8");
httpClient.DefaultRequestHeaders.Add("Accept",
    "text/html,application/xhtml+xml,application/xml;q=0.9,*/*;q=0.8");

var olxHttp = new OlxHttpClient(httpClient, loggerFactory.CreateLogger<OlxHttpClient>());
var parser  = new OlxPageParser(loggerFactory.CreateLogger<OlxPageParser>());

// __ Scraping __
var allListings = new List<ParsedListing>();

foreach (var startUrl in startUrls)
{
    logger.LogInformation("-- Scraping: {Url}", startUrl);

    for (var page = 1; page <= maxPages; page++)
    {
        var url = OlxHttpClient.BuildPageUrl(startUrl, page);
        logger.LogInformation("  Fetching page {Page}: {Url}", page, url);

        HtmlDocument? doc = null;
        try { doc = await olxHttp.GetPageAsync(url); }
        catch (Exception ex) { logger.LogError(ex, "  Failed to fetch page {Page}", page); break; }

        if (doc is null) { logger.LogWarning("  Null document on page {Page}, stopping", page); break; }

        var listings = parser.ParseListings(doc);
        logger.LogInformation("  Page {Page}: found {Count} listings", page, listings.Count);

        if (listings.Count == 0) { logger.LogInformation("  Empty page, stopping"); break; }

        foreach (var l in listings)
            logger.LogDebug("    [{Id}] {Title} | {Price} {Cur}",
                l.ExternalId, l.Title, l.Price?.ToString() ?? "null", l.Currency);

        allListings.AddRange(listings);

        if (!parser.HasNextPage(doc))
        {
            logger.LogInformation("  No next-page link, stopping at page {Page}", page);
            break;
        }

        if (page < maxPages)
        {
            var delay = Random.Shared.Next(1200, 2800);
            logger.LogDebug("  Waiting {Ms}ms before next page...", delay);
            await Task.Delay(delay);
        }
    }
}

// __ Dedup __
var unique = allListings
    .GroupBy(l => l.ExternalId)
    .Select(g => g.First())
    .ToList();

logger.LogInformation("Total: {Total} listings, {Unique} unique after dedup",
    allListings.Count, unique.Count);

// __ Persist to DB __
var listingsNew     = 0;
var listingsUpdated = 0;

await using (var scope = sp.CreateAsyncScope())
{
    var uow = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

    var run = new ScrapingRun
    {
        StartedAt     = DateTimeOffset.UtcNow,
        Status        = ScrapingRunStatus.Running,
        CategorySlug  = ExtractCategorySlug(startUrls[0]),
        TotalPages    = maxPages,
        ListingsFound = unique.Count
    };
    await uow.ScrapingRuns.AddAsync(run);
    await uow.SaveChangesAsync();
    logger.LogInformation("ScrapingRun #{Id} created", run.Id);

    var catSlug  = run.CategorySlug;
    var category = await uow.Categories.GetBySlugAsync(catSlug);
    if (category is null)
    {
        category = new Category { Name = "Квартири", Slug = catSlug };
        await uow.Categories.AddAsync(category);
        await uow.SaveChangesAsync();
        logger.LogInformation("Created category '{Slug}'", catSlug);
    }

    foreach (var pl in unique)
    {
        var city     = string.IsNullOrWhiteSpace(pl.City) ? "Івано-Франківськ" : pl.City.Trim();
        var location = await uow.Locations.GetByCityAsync(city);
        if (location is null)
        {
            location = new Location { City = city, Region = "Івано-Франківська" };
            await uow.Locations.AddAsync(location);
            await uow.SaveChangesAsync();
        }

        var existing = await uow.Listings.GetByExternalIdAsync(pl.ExternalId);
        if (existing is null)
        {
            var listing = new Listing
            {
                ExternalId    = pl.ExternalId,
                Title         = pl.Title,
                Description   = string.Empty,
                Price         = pl.Price,
                Currency      = pl.Currency,
                Url           = pl.Url,
                CategoryId    = category.Id,
                LocationId    = location.Id,
                ScrapingRunId = run.Id,
                PublishedAt   = DateTimeOffset.UtcNow,
                ScrapedAt     = DateTimeOffset.UtcNow,
                UpdatedAt     = DateTimeOffset.UtcNow,
                Status        = ListingStatus.Active,
                IsNew         = true
            };

            if (!string.IsNullOrEmpty(pl.ThumbnailUrl))
                listing.Images.Add(new ListingImage
                {
                    OriginalUrl = pl.ThumbnailUrl,
                    SortOrder   = 0
                });

            await uow.Listings.AddAsync(listing);
            listingsNew++;
        }
        else
        {
            existing.Title     = pl.Title;
            existing.Price     = pl.Price;
            existing.Currency  = pl.Currency;
            existing.UpdatedAt = DateTimeOffset.UtcNow;
            existing.IsNew     = false;
            uow.Listings.Update(existing);
            listingsUpdated++;
        }
    }

    await uow.SaveChangesAsync();

    run.CompletedAt     = DateTimeOffset.UtcNow;
    run.Status          = ScrapingRunStatus.Completed;
    run.PagesScraped    = allListings.Count > 0 ? (int)Math.Ceiling((double)allListings.Count / 50) : 0;
    run.ListingsNew     = listingsNew;
    run.ListingsUpdated = listingsUpdated;
    uow.ScrapingRuns.Update(run);
    await uow.SaveChangesAsync();

    logger.LogInformation("ScrapingRun #{Id} completed", run.Id);
}

// __ Summary __
logger.LogInformation("");
logger.LogInformation("=== Summary ===");
logger.LogInformation("  Total scraped : {Total}",     allListings.Count);
logger.LogInformation("  Unique        : {Unique}",    unique.Count);
logger.LogInformation("  New in DB     : {New}",       listingsNew);
logger.LogInformation("  Updated in DB : {Updated}",   listingsUpdated);
logger.LogInformation("  Продаж        : {Sale}",      unique.Count(l => !IsRental(l.Title)));
logger.LogInformation("  Оренда        : {Rent}",      unique.Count(l => IsRental(l.Title)));
logger.LogInformation("  З ціною       : {WithPrice}", unique.Count(l => l.Price.HasValue));
logger.LogInformation("  Без ціни      : {NoPrice}",   unique.Count(l => !l.Price.HasValue));

if (unique.Any(l => l.Price.HasValue))
{
    var pricesUah = unique
        .Where(l => l.Price.HasValue && l.Currency == "UAH")
        .Select(l => l.Price!.Value)
        .ToList();
    if (pricesUah.Count > 0)
        logger.LogInformation("  Ціна UAH min/avg/max: {Min:N0} / {Avg:N0} / {Max:N0}",
            pricesUah.Min(), pricesUah.Average(), pricesUah.Max());
}

logger.LogInformation("");
logger.LogInformation("Top-10 оголошень:");
foreach (var l in unique.Take(10))
    logger.LogInformation("  {Id,-12} | {Price,12} {Cur} | {Title}",
        l.ExternalId, l.Price?.ToString("N0") ?? "Договірна", l.Currency,
        l.Title[..Math.Min(50, l.Title.Length)]);

logger.LogInformation("Done. Log: {Log}", logFile);

// __ Helpers __
static bool IsRental(string title) =>
    new[] { "оренд", "здам", "здається", "здаю", "зніму" }
        .Any(k => title.Contains(k, StringComparison.OrdinalIgnoreCase));

static string ExtractCategorySlug(string url)
{
    var uri      = new Uri(url);
    var segments = uri.Segments
        .Select(s => s.Trim('/'))
        .Where(s => !string.IsNullOrWhiteSpace(s))
        .ToArray();
    return segments.Length >= 3 ? segments[2] : "kvartiry";
}
