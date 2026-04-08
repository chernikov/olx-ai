using Microsoft.EntityFrameworkCore;
using OLX.Core.DTOs;
using OLX.Core.Entities;
using OLX.Core.Interfaces;
using OLX.Data.Context;

namespace OLX.Data.Repositories;

public class ListingRepository : IListingRepository
{
    private readonly OlxDbContext _ctx;

    public ListingRepository(OlxDbContext ctx) => _ctx = ctx;

    public Task<Listing?> GetByExternalIdAsync(string externalId, CancellationToken ct = default) =>
        _ctx.Listings.FirstOrDefaultAsync(l => l.ExternalId == externalId, ct);

    public Task<Listing?> GetByIdAsync(int id, CancellationToken ct = default) =>
        _ctx.Listings
            .Include(l => l.Category)
            .Include(l => l.Location)
            .Include(l => l.Images)
            .FirstOrDefaultAsync(l => l.Id == id, ct);

    public async Task AddAsync(Listing listing, CancellationToken ct = default) =>
        await _ctx.Listings.AddAsync(listing, ct);

    public void Update(Listing listing) =>
        _ctx.Listings.Update(listing);

    public Task<int> CountAsync(CancellationToken ct = default) =>
        _ctx.Listings.CountAsync(ct);

    public async Task<PagedResult<ListingDto>> GetPagedAsync(ListingFilterDto filter, CancellationToken ct = default)
    {
        var q = _ctx.Listings
            .Include(l => l.Category)
            .Include(l => l.Location)
            .Include(l => l.Images)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.SearchText))
            q = q.Where(l => l.Title.Contains(filter.SearchText));

        if (!string.IsNullOrWhiteSpace(filter.CategorySlug))
            q = q.Where(l => l.Category.Slug == filter.CategorySlug);

        if (!string.IsNullOrWhiteSpace(filter.City))
            q = q.Where(l => l.Location.City == filter.City);

        if (filter.PriceMin.HasValue)
            q = q.Where(l => l.Price >= filter.PriceMin.Value);

        if (filter.PriceMax.HasValue)
            q = q.Where(l => l.Price <= filter.PriceMax.Value);

        if (filter.DateFrom.HasValue)
            q = q.Where(l => l.ScrapedAt >= filter.DateFrom.Value);

        if (filter.DateTo.HasValue)
            q = q.Where(l => l.ScrapedAt <= filter.DateTo.Value);

        q = filter.SortField switch
        {
            "Price"       => filter.SortDescending ? q.OrderByDescending(l => l.Price)       : q.OrderBy(l => l.Price),
            "PublishedAt" => filter.SortDescending ? q.OrderByDescending(l => l.PublishedAt) : q.OrderBy(l => l.PublishedAt),
            _             => filter.SortDescending ? q.OrderByDescending(l => l.ScrapedAt)   : q.OrderBy(l => l.ScrapedAt)
        };

        var total = await q.CountAsync(ct);

        var items = await q
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .Select(l => new ListingDto
            {
                Id           = l.Id,
                ExternalId   = l.ExternalId,
                Title        = l.Title,
                Description  = l.Description,
                Price        = l.Price,
                Currency     = l.Currency,
                Url          = l.Url,
                CategoryName = l.Category.Name,
                CategorySlug = l.Category.Slug,
                City         = l.Location.City,
                Region       = l.Location.Region,
                PublishedAt  = l.PublishedAt,
                ScrapedAt    = l.ScrapedAt,
                Status       = l.Status,
                IsNew        = l.IsNew,
                ImageUrls    = l.Images.OrderBy(i => i.SortOrder).Select(i => i.OriginalUrl).ToList(),
                ThumbnailUrl = l.Images.OrderBy(i => i.SortOrder).Select(i => i.OriginalUrl).FirstOrDefault()
            })
            .ToListAsync(ct);

        return new PagedResult<ListingDto>
        {
            Items      = items,
            TotalCount = total,
            Page       = filter.Page,
            PageSize   = filter.PageSize
        };
    }
}
