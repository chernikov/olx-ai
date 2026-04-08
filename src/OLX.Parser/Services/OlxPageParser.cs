using System.Text.RegularExpressions;
using HtmlAgilityPack;
using Microsoft.Extensions.Logging;

namespace OLX.Parser.Services;

public record ParsedListing(
    string ExternalId,
    string Title,
    decimal? Price,
    string Currency,
    string Url,
    string City,
    string PublishedAtRaw,
    string? ThumbnailUrl
);

public class OlxPageParser
{
    private static readonly Regex ExternalIdRegex = new(@"ID[A-Za-z0-9]+", RegexOptions.Compiled);
    private static readonly Regex PriceDigitsRegex = new(@"[\d\s]+", RegexOptions.Compiled);

    private readonly ILogger<OlxPageParser> _logger;

    public OlxPageParser(ILogger<OlxPageParser> logger)
    {
        _logger = logger;
    }

    public List<ParsedListing> ParseListings(HtmlDocument doc)
    {
        var results = new List<ParsedListing>();

        // OLX listing cards: data-cy="l-card"
        var cards = doc.DocumentNode.SelectNodes("//div[@data-cy='l-card']");
        if (cards is null || cards.Count == 0)
        {
            _logger.LogWarning("No listing cards found on page (data-cy='l-card')");
            return results;
        }

        foreach (var card in cards)
        {
            try
            {
                var listing = ParseCard(card);
                if (listing is not null)
                    results.Add(listing);
            }
            catch (Exception ex)
            {
                _logger.LogDebug(ex, "Failed to parse card");
            }
        }

        return results;
    }

    private ParsedListing? ParseCard(HtmlNode card)
    {
        // URL + ExternalId
        var linkNode = card.SelectSingleNode(".//a[@href]");
        if (linkNode is null) return null;

        var href = linkNode.GetAttributeValue("href", "");
        var url = href.StartsWith("http") ? href : $"https://www.olx.ua{href}";

        var externalIdMatch = ExternalIdRegex.Match(url);
        if (!externalIdMatch.Success) return null;
        var externalId = externalIdMatch.Value;

        // Title — h6, h4, or h3 inside card
        var titleNode = card.SelectSingleNode(".//h6")
                     ?? card.SelectSingleNode(".//h4")
                     ?? card.SelectSingleNode(".//h3");
        var title = titleNode is not null
            ? HtmlEntity.DeEntitize(titleNode.InnerText.Trim())
            : string.Empty;

        if (string.IsNullOrWhiteSpace(title)) return null;

        // Price
        var (price, currency) = ParsePrice(card);

        // Location/date — data-testid="location-date"
        var locationNode = card.SelectSingleNode(".//*[@data-testid='location-date']");
        var locationText = locationNode?.InnerText.Trim() ?? string.Empty;
        var (city, publishedAtRaw) = ParseLocationDate(locationText);

        // Thumbnail
        var imgNode = card.SelectSingleNode(".//img[@src]");
        var thumbnailUrl = imgNode?.GetAttributeValue("src", null);

        return new ParsedListing(externalId, title, price, currency, url, city, publishedAtRaw, thumbnailUrl);
    }

    // Matches decimal separator + 2 digits at end: ",20" or ".20"
    private static readonly Regex DecimalCentsRegex = new(@"[,\.]\d{2}(?=\s*(грн|\$|USD|UAH|$))", RegexOptions.Compiled);

    private static (decimal? Price, string Currency) ParsePrice(HtmlNode card)
    {
        var priceNode = card.SelectSingleNode(".//*[@data-testid='ad-price']")
                     ?? card.SelectSingleNode(".//*[contains(@class,'price')]");

        if (priceNode is null) return (null, "UAH");

        var text = priceNode.InnerText.Trim();

        if (text.Contains("Договірна", StringComparison.OrdinalIgnoreCase) ||
            text.Contains("Безкоштовно", StringComparison.OrdinalIgnoreCase))
            return (null, "UAH");

        var currency = text.Contains('$') ? "USD" : "UAH";

        // Strip decimal cents before extracting digits:
        // "23 662,20 грн" → "23 662 грн" → "23662"
        var cleaned = DecimalCentsRegex.Replace(text, "");
        var digits = string.Concat(cleaned.Where(char.IsDigit));
        if (decimal.TryParse(digits, out var price))
            return (price, currency);

        return (null, currency);
    }

    private static (string City, string PublishedAtRaw) ParseLocationDate(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return ("Івано-Франківськ", string.Empty);

        // Format: "Івано-Франківськ - Сьогодні о 10:00" or "Івано-Франківськ, Сьогодні"
        var separators = new[] { " - ", ", " };
        foreach (var sep in separators)
        {
            var idx = text.IndexOf(sep, StringComparison.Ordinal);
            if (idx > 0)
                return (text[..idx].Trim(), text[(idx + sep.Length)..].Trim());
        }

        return (text.Trim(), string.Empty);
    }

    public bool HasNextPage(HtmlDocument doc)
    {
        // Check for "next page" link
        var nextLink = doc.DocumentNode.SelectSingleNode("//a[@data-testid='pagination-forward']")
                    ?? doc.DocumentNode.SelectSingleNode("//a[contains(@class,'pagination-next')]")
                    ?? doc.DocumentNode.SelectSingleNode("//a[@aria-label='Наступна сторінка']");
        return nextLink is not null;
    }
}
