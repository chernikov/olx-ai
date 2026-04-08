using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OLX.Core.Entities;

namespace OLX.Data.Configurations;

public class LocationConfiguration : IEntityTypeConfiguration<Location>
{
    public void Configure(EntityTypeBuilder<Location> builder)
    {
        builder.HasKey(x => x.Id);
        builder.HasIndex(x => x.City);

        builder.Property(x => x.City).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Region).HasMaxLength(200);
        builder.Property(x => x.Country).HasMaxLength(100).HasDefaultValue("Ukraine");
    }
}
