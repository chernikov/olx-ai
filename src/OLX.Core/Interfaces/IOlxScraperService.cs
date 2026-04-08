namespace OLX.Core.Interfaces;

public interface IOlxScraperService
{
    Task RunAsync(CancellationToken ct = default);
}
