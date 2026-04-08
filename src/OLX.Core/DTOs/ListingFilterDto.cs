namespace OLX.Core.DTOs;

public class ListingFilterDto
{
    public string? SearchText { get; set; }
    public string? CategorySlug { get; set; }
    public string? City { get; set; }
    public decimal? PriceMin { get; set; }
    public decimal? PriceMax { get; set; }
    public DateTimeOffset? DateFrom { get; set; }
    public DateTimeOffset? DateTo { get; set; }
    public string SortField { get; set; } = "ScrapedAt";
    public bool SortDescending { get; set; } = true;
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 24;
}
