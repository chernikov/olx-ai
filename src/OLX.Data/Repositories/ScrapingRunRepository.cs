using Microsoft.EntityFrameworkCore;
using OLX.Core.DTOs;
using OLX.Core.Entities;
using OLX.Core.Interfaces;
using OLX.Data.Context;

namespace OLX.Data.Repositories;

public class ScrapingRunRepository : IScrapingRunRepository
{
    private readonly OlxDbContext _ctx;

    public ScrapingRunRepository(OlxDbContext ctx) => _ctx = ctx;

    public Task<ScrapingRun?> GetByIdAsync(int id, CancellationToken ct = default) =>
        _ctx.ScrapingRuns.FirstOrDefaultAsync(r => r.Id == id, ct);

    public async Task<List<ScrapingRunDto>> GetRecentAsync(int count = 10, CancellationToken ct = default) =>
        await _ctx.ScrapingRuns
            .OrderByDescending(r => r.StartedAt)
            .Take(count)
            .Select(r => new ScrapingRunDto
            {
                Id              = r.Id,
                StartedAt       = r.StartedAt,
                CompletedAt     = r.CompletedAt,
                Status          = r.Status,
                CategorySlug    = r.CategorySlug,
                SearchQuery     = r.SearchQuery,
                PagesScraped    = r.PagesScraped,
                ListingsFound   = r.ListingsFound,
                ListingsNew     = r.ListingsNew,
                ListingsUpdated = r.ListingsUpdated,
                ErrorMessage    = r.ErrorMessage
            })
            .ToListAsync(ct);

    public async Task AddAsync(ScrapingRun run, CancellationToken ct = default) =>
        await _ctx.ScrapingRuns.AddAsync(run, ct);

    public void Update(ScrapingRun run) =>
        _ctx.ScrapingRuns.Update(run);
}
