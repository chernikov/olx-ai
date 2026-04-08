using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OLX.Core.Entities;

namespace OLX.Data.Configurations;

public class ListingConfiguration : IEntityTypeConfiguration<Listing>
{
    public void Configure(EntityTypeBuilder<Listing> builder)
    {
        builder.HasKey(x => x.Id);
        builder.HasIndex(x => x.ExternalId).IsUnique();
        builder.HasIndex(x => x.Url).IsUnique();
        builder.HasIndex(x => x.ScrapedAt);
        builder.HasIndex(x => x.Status);

        builder.Property(x => x.ExternalId).HasMaxLength(100).IsRequired();
        builder.Property(x => x.Title).HasMaxLength(500).IsRequired();
        builder.Property(x => x.Description).HasColumnType("nvarchar(max)");
        builder.Property(x => x.Price).HasColumnType("decimal(18,2)");
        builder.Property(x => x.Currency).HasMaxLength(3).HasDefaultValue("UAH");
        builder.Property(x => x.Url).HasMaxLength(1000).IsRequired();
        builder.Property(x => x.Status).HasConversion<string>();

        builder.HasOne(x => x.Category).WithMany(c => c.Listings)
            .HasForeignKey(x => x.CategoryId).OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Location).WithMany(l => l.Listings)
            .HasForeignKey(x => x.LocationId).OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.ScrapingRun).WithMany(r => r.Listings)
            .HasForeignKey(x => x.ScrapingRunId).OnDelete(DeleteBehavior.Restrict);
    }
}
