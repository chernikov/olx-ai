using Microsoft.EntityFrameworkCore;
using OLX.Core.Entities;
using OLX.Core.Interfaces;
using OLX.Data.Context;

namespace OLX.Data.Repositories;

public class LocationRepository : ILocationRepository
{
    private readonly OlxDbContext _ctx;

    public LocationRepository(OlxDbContext ctx) => _ctx = ctx;

    public Task<Location?> GetByCityAsync(string city, CancellationToken ct = default) =>
        _ctx.Locations.FirstOrDefaultAsync(l => l.City == city, ct);

    public Task<List<Location>> GetAllAsync(CancellationToken ct = default) =>
        _ctx.Locations.ToListAsync(ct);

    public async Task AddAsync(Location location, CancellationToken ct = default) =>
        await _ctx.Locations.AddAsync(location, ct);
}
