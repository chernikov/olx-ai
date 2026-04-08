using OLX.Core.DTOs;
using OLX.Core.Entities;

namespace OLX.Core.Interfaces;

public interface IScrapingRunRepository
{
    Task<ScrapingRun?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<List<ScrapingRunDto>> GetRecentAsync(int count = 10, CancellationToken ct = default);
    Task AddAsync(ScrapingRun run, CancellationToken ct = default);
    void Update(ScrapingRun run);
}
