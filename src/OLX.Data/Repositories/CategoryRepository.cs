using Microsoft.EntityFrameworkCore;
using OLX.Core.Entities;
using OLX.Core.Interfaces;
using OLX.Data.Context;

namespace OLX.Data.Repositories;

public class CategoryRepository : ICategoryRepository
{
    private readonly OlxDbContext _ctx;

    public CategoryRepository(OlxDbContext ctx) => _ctx = ctx;

    public Task<Category?> GetBySlugAsync(string slug, CancellationToken ct = default) =>
        _ctx.Categories.FirstOrDefaultAsync(c => c.Slug == slug, ct);

    public Task<List<Category>> GetAllAsync(CancellationToken ct = default) =>
        _ctx.Categories.Include(c => c.Children).ToListAsync(ct);

    public async Task AddAsync(Category category, CancellationToken ct = default) =>
        await _ctx.Categories.AddAsync(category, ct);
}
