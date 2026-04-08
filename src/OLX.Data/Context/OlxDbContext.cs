using Microsoft.EntityFrameworkCore;
using OLX.Core.Entities;

namespace OLX.Data.Context;

public class OlxDbContext : DbContext
{
    public OlxDbContext(DbContextOptions<OlxDbContext> options) : base(options) { }

    public DbSet<Listing> Listings => Set<Listing>();
    public DbSet<ListingImage> ListingImages => Set<ListingImage>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Location> Locations => Set<Location>();
    public DbSet<ScrapingRun> ScrapingRuns => Set<ScrapingRun>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(OlxDbContext).Assembly);
    }
}
