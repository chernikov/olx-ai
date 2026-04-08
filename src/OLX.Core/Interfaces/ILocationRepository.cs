using OLX.Core.Entities;

namespace OLX.Core.Interfaces;

public interface ILocationRepository
{
    Task<Location?> GetByCityAsync(string city, CancellationToken ct = default);
    Task<List<Location>> GetAllAsync(CancellationToken ct = default);
    Task AddAsync(Location location, CancellationToken ct = default);
}
