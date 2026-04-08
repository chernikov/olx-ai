using OLX.Core.DTOs;
using OLX.Core.Entities;

namespace OLX.Core.Interfaces;

public interface IListingRepository
{
    Task<Listing?> GetByExternalIdAsync(string externalId, CancellationToken ct = default);
    Task<Listing?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<PagedResult<ListingDto>> GetPagedAsync(ListingFilterDto filter, CancellationToken ct = default);
    Task AddAsync(Listing listing, CancellationToken ct = default);
    void Update(Listing listing);
    Task<int> CountAsync(CancellationToken ct = default);
}
