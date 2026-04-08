using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace OLX.Data.Context;

public class OlxDbContextFactory : IDesignTimeDbContextFactory<OlxDbContext>
{
    public OlxDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<OlxDbContext>();
        optionsBuilder.UseSqlServer(
            "Server=(localdb)\\mssqllocaldb;Database=OlxDb;Trusted_Connection=True;");
        return new OlxDbContext(optionsBuilder.Options);
    }
}
