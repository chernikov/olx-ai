using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using OLX.Core.Interfaces;
using OLX.Core.Settings;

namespace OLX.Parser.BackgroundServices;

public class ScrapingBackgroundService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ScrapingSettings _settings;
    private readonly ILogger<ScrapingBackgroundService> _logger;

    public ScrapingBackgroundService(
        IServiceScopeFactory scopeFactory,
        IOptions<ScrapingSettings> settings,
        ILogger<ScrapingBackgroundService> logger)
    {
        _scopeFactory = scopeFactory;
        _settings = settings.Value;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation(
            "Scraping background service started. Interval: {Minutes} min",
            _settings.PollingIntervalMinutes);

        // Run immediately on startup, then on schedule
        while (!stoppingToken.IsCancellationRequested)
        {
            await RunScrapingAsync(stoppingToken);

            var delay = TimeSpan.FromMinutes(_settings.PollingIntervalMinutes);
            _logger.LogInformation("Next scraping in {Minutes} minutes", _settings.PollingIntervalMinutes);

            try
            {
                await Task.Delay(delay, stoppingToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }
        }

        _logger.LogInformation("Scraping background service stopped");
    }

    private async Task RunScrapingAsync(CancellationToken ct)
    {
        using var scope = _scopeFactory.CreateScope();
        var scraper = scope.ServiceProvider.GetRequiredService<IOlxScraperService>();

        try
        {
            _logger.LogInformation("Starting scheduled scraping run at {Time}", DateTimeOffset.UtcNow);
            await scraper.RunAsync(ct);
            _logger.LogInformation("Scraping run completed at {Time}", DateTimeOffset.UtcNow);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogError(ex, "Unhandled error in scraping background service");
        }
    }
}
