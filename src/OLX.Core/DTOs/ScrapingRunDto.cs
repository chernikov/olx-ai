using OLX.Core.Enums;

namespace OLX.Core.DTOs;

public class ScrapingRunDto
{
    public int Id { get; set; }
    public DateTimeOffset StartedAt { get; set; }
    public DateTimeOffset? CompletedAt { get; set; }
    public ScrapingRunStatus Status { get; set; }
    public string CategorySlug { get; set; } = string.Empty;
    public string? SearchQuery { get; set; }
    public int PagesScraped { get; set; }
    public int ListingsFound { get; set; }
    public int ListingsNew { get; set; }
    public int ListingsUpdated { get; set; }
    public string? ErrorMessage { get; set; }
    public TimeSpan? Duration => CompletedAt.HasValue ? CompletedAt.Value - StartedAt : null;
}
