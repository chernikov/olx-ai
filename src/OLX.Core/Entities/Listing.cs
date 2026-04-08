using OLX.Core.Enums;

namespace OLX.Core.Entities;

public class Listing
{
    public int Id { get; set; }
    public string ExternalId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal? Price { get; set; }
    public string Currency { get; set; } = "UAH";
    public string Url { get; set; } = string.Empty;
    public int CategoryId { get; set; }
    public int LocationId { get; set; }
    public DateTimeOffset PublishedAt { get; set; }
    public DateTimeOffset ScrapedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public ListingStatus Status { get; set; } = ListingStatus.Active;
    public bool IsNew { get; set; } = true;
    public int ScrapingRunId { get; set; }

    public Category Category { get; set; } = null!;
    public Location Location { get; set; } = null!;
    public ScrapingRun ScrapingRun { get; set; } = null!;
    public ICollection<ListingImage> Images { get; set; } = new List<ListingImage>();
}
