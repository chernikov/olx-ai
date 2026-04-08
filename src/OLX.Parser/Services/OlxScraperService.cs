using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using OLX.Core.Entities;
using OLX.Core.Enums;
using OLX.Core.Interfaces;
using OLX.Core.Settings;
using OLX.Parser.Http;

namespace OLX.Parser.Services;

public class OlxScraperService : IOlxScraperService
{
    private readonly OlxHttpClient _http;
    private readonly OlxPageParser _parser;
    private readonly IUnitOfWork _uow;
    private readonly ScrapingSettings _settings;
    private readonly ILogger<OlxScraperService> _logger;

    // Category slugs derived from listing title keywords
    private static readonly string[] RentalKeywords = ["оренд", "здам", "здається", "здаю", "зніму", "rent"];

    public OlxScraperService(
        OlxHttpClient http,
        OlxPageParser parser,
        IUnitOfWork uow,
        IOptions<ScrapingSettings> settings,
        ILogger<OlxScraperService> logger)
    {
        _http = http;
        _parser = parser;
        _uow = uow;
        _settings = settings.Value;
        _logger = logger;
    }

    public async Task RunAsync(CancellationToken ct = default)
    {
        var urls = _settings.StartUrls;
        if (urls.Count == 0)
        {
            _logger.LogWarning("No StartUrls configured in ScrapingSettings");
            return;
        }

        _logger.LogInformation("Starting scraping run for {Count} URL(s)", urls.Count);

        foreach (var startUrl in urls)
        {
            if (ct.IsCancellationRequested) break;
            await ScrapeUrlAsync(startUrl, ct);
        }
    }

    private async Task ScrapeUrlAsync(string startUrl, CancellationToken ct)
    {
        var run = new ScrapingRun
        {
            StartedAt = DateTimeOffset.UtcNow,
            Status = ScrapingRunStatus.Running,
            CategorySlug = "kvartiry",
            TotalPages = _settings.MaxPagesPerRun
        };

        await _uow.ScrapingRuns.AddAsync(run, ct);
        await _uow.SaveChangesAsync(ct);

        try
        {
            var allParsed = new List<ParsedListing>();

            for (var page = 1; page <= _settings.MaxPagesPerRun; page++)
            {
                if (ct.IsCancellationRequested) break;

                var url = OlxHttpClient.BuildPageUrl(startUrl, page);
                _logger.LogInformation("Scraping page {Page}: {Url}", page, url);

                var doc = await _http.GetPageAsync(url, ct);
                if (doc is null)
                {
                    _logger.LogWarning("Got null document for page {Page}, stopping", page);
                    break;
                }

                var listings = _parser.ParseListings(doc);
                if (listings.Count == 0)
                {
                    _logger.LogInformation("No listings on page {Page}, end of pagination", page);
                    break;
                }

                allParsed.AddRange(listings);
                run.PagesScraped = page;

                // Respect delay between requests
                if (page < _settings.MaxPagesPerRun && _parser.HasNextPage(doc))
                {
                    var delay = Random.Shared.Next(_settings.RequestDelayMinMs, _settings.RequestDelayMaxMs);
                    await Task.Delay(delay, ct);
                }
                else if (!_parser.HasNextPage(doc))
                {
                    _logger.LogInformation("No next page link found after page {Page}", page);
                    break;
                }
            }

            // Deduplicate by ExternalId
            var unique = allParsed
                .GroupBy(l => l.ExternalId)
                .Select(g => g.First())
                .ToList();

            _logger.LogInformation("Found {Total} listings ({Unique} unique)", allParsed.Count, unique.Count);

            var (created, updated) = await SaveListingsAsync(unique, run.Id, ct);

            run.ListingsFound = unique.Count;
            run.ListingsNew = created;
            run.ListingsUpdated = updated;
            run.Status = ScrapingRunStatus.Completed;
            run.CompletedAt = DateTimeOffset.UtcNow;
        }
        catch (OperationCanceledException)
        {
            run.Status = ScrapingRunStatus.Cancelled;
            run.CompletedAt = DateTimeOffset.UtcNow;
            _logger.LogInformation("Scraping cancelled");
        }
        catch (Exception ex)
        {
            run.Status = ScrapingRunStatus.Failed;
            run.ErrorMessage = ex.Message;
            run.CompletedAt = DateTimeOffset.UtcNow;
            _logger.LogError(ex, "Scraping failed");
        }
        finally
        {
            _uow.ScrapingRuns.Update(run);
            await _uow.SaveChangesAsync(ct);
        }
    }

    private async Task<(int Created, int Updated)> SaveListingsAsync(
        List<ParsedListing> parsed, int runId, CancellationToken ct)
    {
        var created = 0;
        var updated = 0;

        foreach (var p in parsed)
        {
            var existing = await _uow.Listings.GetByExternalIdAsync(p.ExternalId, ct);
            var category = await ResolveCategory(p.Title, ct);
            var location = await ResolveLocation(p.City, ct);

            if (existing is null)
            {
                var listing = new Listing
                {
                    ExternalId = p.ExternalId,
                    Title = p.Title,
                    Price = p.Price,
                    Currency = p.Currency,
                    Url = p.Url,
                    CategoryId = category.Id,
                    LocationId = location.Id,
                    PublishedAt = ParsePublishedAt(p.PublishedAtRaw),
                    ScrapedAt = DateTimeOffset.UtcNow,
                    UpdatedAt = DateTimeOffset.UtcNow,
                    Status = ListingStatus.Active,
                    IsNew = true,
                    ScrapingRunId = runId
                };
                await _uow.Listings.AddAsync(listing, ct);
                created++;
            }
            else
            {
                // Update price and status if changed
                if (existing.Price != p.Price || existing.Status != ListingStatus.Active)
                {
                    existing.Price = p.Price;
                    existing.Currency = p.Currency;
                    existing.Status = ListingStatus.Active;
                    existing.UpdatedAt = DateTimeOffset.UtcNow;
                    existing.IsNew = false;
                    _uow.Listings.Update(existing);
                    updated++;
                }
            }
        }

        await _uow.SaveChangesAsync(ct);
        return (created, updated);
    }

    private async Task<Category> ResolveCategory(string title, CancellationToken ct)
    {
        var isRental = RentalKeywords.Any(k => title.Contains(k, StringComparison.OrdinalIgnoreCase));
        var slug = isRental ? "orenda" : "prodazh";
        var name = isRental ? "Оренда" : "Продаж";

        var category = await _uow.Categories.GetBySlugAsync(slug, ct);
        if (category is null)
        {
            category = new Category { Name = name, Slug = slug };
            await _uow.Categories.AddAsync(category, ct);
            await _uow.SaveChangesAsync(ct);
        }

        return category;
    }

    private async Task<Location> ResolveLocation(string city, CancellationToken ct)
    {
        var cityName = string.IsNullOrWhiteSpace(city) ? "Івано-Франківськ" : city;

        var location = await _uow.Locations.GetByCityAsync(cityName, ct);
        if (location is null)
        {
            location = new Location { City = cityName, Country = "Ukraine" };
            await _uow.Locations.AddAsync(location, ct);
            await _uow.SaveChangesAsync(ct);
        }

        return location;
    }

    private static DateTimeOffset ParsePublishedAt(string raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
            return DateTimeOffset.UtcNow;

        // Try ISO 8601
        if (DateTimeOffset.TryParse(raw, out var dt))
            return dt;

        // OLX Ukrainian dates: "Сьогодні о 10:00", "Вчора о 15:30", "14 квіт."
        var today = DateTimeOffset.UtcNow;

        if (raw.StartsWith("Сьогодні", StringComparison.OrdinalIgnoreCase))
        {
            var timePart = raw.Replace("Сьогодні о", "").Trim();
            if (TimeOnly.TryParse(timePart, out var time))
                return today.Date + time.ToTimeSpan();
            return today;
        }

        if (raw.StartsWith("Вчора", StringComparison.OrdinalIgnoreCase))
        {
            var timePart = raw.Replace("Вчора о", "").Trim();
            if (TimeOnly.TryParse(timePart, out var time))
                return today.AddDays(-1).Date + time.ToTimeSpan();
            return today.AddDays(-1);
        }

        return today;
    }
}
