using OLX.Core.Entities;

namespace OLX.Core.Interfaces;

public interface ICategoryRepository
{
    Task<Category?> GetBySlugAsync(string slug, CancellationToken ct = default);
    Task<List<Category>> GetAllAsync(CancellationToken ct = default);
    Task AddAsync(Category category, CancellationToken ct = default);
}
