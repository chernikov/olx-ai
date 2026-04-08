using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OLX.Core.Interfaces;
using OLX.Core.Settings;
using OLX.Parser.BackgroundServices;
using OLX.Parser.Http;
using OLX.Parser.Services;

namespace OLX.Parser.Extensions;

public static class ParserServiceExtensions
{
    public static IServiceCollection AddOlxParser(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<ScrapingSettings>(
            configuration.GetSection(ScrapingSettings.SectionName));

        services.AddHttpClient<OlxHttpClient>(client =>
        {
            client.DefaultRequestHeaders.Add("User-Agent",
                "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 " +
                "(KHTML, like Gecko) Chrome/124.0.0.0 Safari/537.36");
            client.DefaultRequestHeaders.Add("Accept-Language", "uk-UA,uk;q=0.9,en;q=0.8");
            client.DefaultRequestHeaders.Add("Accept",
                "text/html,application/xhtml+xml,application/xml;q=0.9,*/*;q=0.8");
            client.Timeout = TimeSpan.FromSeconds(30);
        });

        services.AddSingleton<OlxPageParser>();
        services.AddScoped<IOlxScraperService, OlxScraperService>();
        services.AddHostedService<ScrapingBackgroundService>();

        return services;
    }
}
