namespace OLX.Core.DTOs;

public class ReportRequestDto
{
    public DateTimeOffset DateFrom { get; set; } = DateTimeOffset.UtcNow.AddDays(-30);
    public DateTimeOffset DateTo { get; set; } = DateTimeOffset.UtcNow;
    public string? CategorySlug { get; set; }
    public string Format { get; set; } = "html";
}

public class ReportResultDto
{
    public string Title { get; set; } = string.Empty;
    public DateTimeOffset GeneratedAt { get; set; }
    public int TotalListings { get; set; }
    public int NewListings { get; set; }
    public decimal? AveragePrice { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public List<CategoryStatDto> ByCategory { get; set; } = new();
    public List<LocationStatDto> ByLocation { get; set; } = new();
    public List<DailyStatDto> ByDay { get; set; } = new();
    public string? HtmlContent { get; set; }
    public byte[]? PdfContent { get; set; }
}

public class CategoryStatDto
{
    public string CategoryName { get; set; } = string.Empty;
    public int Count { get; set; }
    public decimal? AveragePrice { get; set; }
}

public class LocationStatDto
{
    public string City { get; set; } = string.Empty;
    public int Count { get; set; }
}

public class DailyStatDto
{
    public DateOnly Date { get; set; }
    public int Count { get; set; }
    public int NewCount { get; set; }
}
