using OLX.Core.Interfaces;
using OLX.Data.Context;

namespace OLX.Data;

public class UnitOfWork : IUnitOfWork
{
    private readonly OlxDbContext _ctx;

    public UnitOfWork(
        OlxDbContext ctx,
        IListingRepository listings,
        ICategoryRepository categories,
        ILocationRepository locations,
        IScrapingRunRepository scrapingRuns)
    {
        _ctx         = ctx;
        Listings     = listings;
        Categories   = categories;
        Locations    = locations;
        ScrapingRuns = scrapingRuns;
    }

    public IListingRepository     Listings     { get; }
    public ICategoryRepository    Categories   { get; }
    public ILocationRepository    Locations    { get; }
    public IScrapingRunRepository ScrapingRuns { get; }

    public Task<int> SaveChangesAsync(CancellationToken ct = default) =>
        _ctx.SaveChangesAsync(ct);

    public void Dispose() => _ctx.Dispose();
}
