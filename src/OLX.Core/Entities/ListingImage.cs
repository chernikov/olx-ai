namespace OLX.Core.Entities;

public class ListingImage
{
    public int Id { get; set; }
    public int ListingId { get; set; }
    public string OriginalUrl { get; set; } = string.Empty;
    public string LocalPath { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public int SortOrder { get; set; }
    public DateTimeOffset? DownloadedAt { get; set; }
    public bool IsDownloaded { get; set; }

    public Listing Listing { get; set; } = null!;
}
