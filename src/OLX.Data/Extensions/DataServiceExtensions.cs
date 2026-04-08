using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using OLX.Core.Interfaces;
using OLX.Data.Context;
using OLX.Data.Repositories;

namespace OLX.Data.Extensions;

public static class DataServiceExtensions
{
    public static IServiceCollection AddOlxData(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<OlxDbContext>(opts =>
            opts.UseSqlServer(connectionString));

        services.AddScoped<IListingRepository,     ListingRepository>();
        services.AddScoped<ICategoryRepository,    CategoryRepository>();
        services.AddScoped<ILocationRepository,    LocationRepository>();
        services.AddScoped<IScrapingRunRepository, ScrapingRunRepository>();
        services.AddScoped<IUnitOfWork,            UnitOfWork>();

        return services;
    }
}
