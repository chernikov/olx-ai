namespace OLX.Core.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IListingRepository Listings { get; }
    ICategoryRepository Categories { get; }
    ILocationRepository Locations { get; }
    IScrapingRunRepository ScrapingRuns { get; }
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
