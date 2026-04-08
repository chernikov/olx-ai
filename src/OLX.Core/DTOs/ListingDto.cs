using OLX.Core.Enums;

namespace OLX.Core.DTOs;

public class ListingDto
{
    public int Id { get; set; }
    public string ExternalId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal? Price { get; set; }
    public string Currency { get; set; } = "UAH";
    public string Url { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public string CategorySlug { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string? Region { get; set; }
    public DateTimeOffset PublishedAt { get; set; }
    public DateTimeOffset ScrapedAt { get; set; }
    public ListingStatus Status { get; set; }
    public bool IsNew { get; set; }
    public List<string> ImageUrls { get; set; } = new();
    public string? ThumbnailUrl { get; set; }
}
