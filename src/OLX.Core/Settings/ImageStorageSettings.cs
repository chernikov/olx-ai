namespace OLX.Core.Settings;

public class ImageStorageSettings
{
    public const string SectionName = "ImageStorageSettings";

    public string BasePath { get; set; } = "wwwroot/images/listings";
    public string BaseUrl { get; set; } = "/images/listings";
}
