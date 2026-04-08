using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OLX.Core.Entities;

namespace OLX.Data.Configurations;

public class ScrapingRunConfiguration : IEntityTypeConfiguration<ScrapingRun>
{
    public void Configure(EntityTypeBuilder<ScrapingRun> builder)
    {
        builder.HasKey(x => x.Id);
        builder.HasIndex(x => x.StartedAt);
        builder.HasIndex(x => x.Status);

        builder.Property(x => x.Status).HasConversion<string>();
        builder.Property(x => x.CategorySlug).HasMaxLength(200).IsRequired();
        builder.Property(x => x.SearchQuery).HasMaxLength(500);
        builder.Property(x => x.ErrorMessage).HasColumnType("nvarchar(max)");
    }
}
