using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OLX.Core.Entities;

namespace OLX.Data.Configurations;

public class ListingImageConfiguration : IEntityTypeConfiguration<ListingImage>
{
    public void Configure(EntityTypeBuilder<ListingImage> builder)
    {
        builder.HasKey(x => x.Id);
        builder.HasIndex(x => x.ListingId);

        builder.Property(x => x.OriginalUrl).HasMaxLength(1000).IsRequired();
        builder.Property(x => x.LocalPath).HasMaxLength(500);
        builder.Property(x => x.FileName).HasMaxLength(200);

        builder.HasOne(x => x.Listing).WithMany(l => l.Images)
            .HasForeignKey(x => x.ListingId).OnDelete(DeleteBehavior.Cascade);
    }
}
