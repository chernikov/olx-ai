using HtmlAgilityPack;
using Microsoft.Extensions.Logging;

namespace OLX.Parser.Http;

public class OlxHttpClient
{
    private readonly HttpClient _http;
    private readonly ILogger<OlxHttpClient> _logger;

    public OlxHttpClient(HttpClient http, ILogger<OlxHttpClient> logger)
    {
        _http = http;
        _logger = logger;
    }

    public async Task<HtmlDocument?> GetPageAsync(string url, CancellationToken ct = default)
    {
        try
        {
            var response = await _http.GetAsync(url, ct);
            response.EnsureSuccessStatusCode();

            var html = await response.Content.ReadAsStringAsync(ct);
            var doc = new HtmlDocument();
            doc.LoadHtml(html);
            return doc;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to fetch {Url}", url);
            return null;
        }
    }

    public static string BuildPageUrl(string baseUrl, int page)
    {
        if (page <= 1) return baseUrl;

        var separator = baseUrl.Contains('?') ? "&" : "?";
        return $"{baseUrl}{separator}page={page}";
    }
}
