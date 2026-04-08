using OLX.Core.Entities;

namespace OLX.Core.Interfaces;

public interface IImageStorageService
{
    Task DownloadImagesAsync(Listing listing, IEnumerable<string> imageUrls, CancellationToken ct = default);
    void DeleteImages(string externalId);
}
