namespace OLX.Core.Settings;

public class ScrapingSettings
{
    public const string SectionName = "ScrapingSettings";

    public int PollingIntervalMinutes { get; set; } = 60;
    public List<string> StartUrls { get; set; } = new();
    public int MaxPagesPerRun { get; set; } = 10;
    public int RequestDelayMinMs { get; set; } = 1000;
    public int RequestDelayMaxMs { get; set; } = 3000;
    public int MaxRetries { get; set; } = 3;
    public int MaxImagesPerListing { get; set; } = 5;
}
