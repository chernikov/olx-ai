using OLX.Core.Enums;

namespace OLX.Core.Entities;

public class ScrapingRun
{
    public int Id { get; set; }
    public DateTimeOffset StartedAt { get; set; }
    public DateTimeOffset? CompletedAt { get; set; }
    public ScrapingRunStatus Status { get; set; }
    public string CategorySlug { get; set; } = string.Empty;
    public string? SearchQuery { get; set; }
    public int TotalPages { get; set; }
    public int PagesScraped { get; set; }
    public int ListingsFound { get; set; }
    public int ListingsNew { get; set; }
    public int ListingsUpdated { get; set; }
    public string? ErrorMessage { get; set; }

    public ICollection<Listing> Listings { get; set; } = new List<Listing>();
}
