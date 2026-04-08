using FluentAssertions;
using HtmlAgilityPack;
using Microsoft.Extensions.Logging.Abstractions;
using OLX.Parser.Services;
using Xunit;

namespace OLX.Parser.Tests;

public class OlxPageParserTests
{
    private readonly OlxPageParser _parser = new(NullLogger<OlxPageParser>.Instance);

    private static HtmlDocument LoadFixture(string fileName)
    {
        var path = Path.Combine("Fixtures", fileName);
        var doc = new HtmlDocument();
        doc.Load(path);
        return doc;
    }

    [Fact]
    public void ParseListings_ReturnsAllCards()
    {
        var doc = LoadFixture("sample_page.html");

        var results = _parser.ParseListings(doc);

        results.Should().HaveCount(5);
    }

    [Fact]
    public void ParseListings_ExtractsExternalId()
    {
        var doc = LoadFixture("sample_page.html");

        var results = _parser.ParseListings(doc);

        results[0].ExternalId.Should().Be("ID105vA5");
        results[1].ExternalId.Should().Be("ID1047ni");
        results[2].ExternalId.Should().Be("ID106Qon");
    }

    [Fact]
    public void ParseListings_ExtractsTitle()
    {
        var doc = LoadFixture("sample_page.html");

        var results = _parser.ParseListings(doc);

        results[0].Title.Should().Be("Продаж квартири з ремонтом від власника");
        results[1].Title.Should().Be("здам в оренду 2 кім квартиру жк Липки");
    }

    [Fact]
    public void ParseListings_ExtractsUahPrice()
    {
        var doc = LoadFixture("sample_page.html");

        var results = _parser.ParseListings(doc);

        results[0].Price.Should().Be(4938947m);
        results[0].Currency.Should().Be("UAH");
    }

    [Fact]
    public void ParseListings_ExtractsUsdPrice()
    {
        var doc = LoadFixture("sample_page.html");

        var results = _parser.ParseListings(doc);

        results[2].Price.Should().Be(36900m);
        results[2].Currency.Should().Be("USD");
    }

    [Fact]
    public void ParseListings_NullPriceForDogovірna()
    {
        var doc = LoadFixture("sample_page.html");

        var results = _parser.ParseListings(doc);

        results[3].Price.Should().BeNull();
        results[3].Currency.Should().Be("UAH");
    }

    [Fact]
    public void ParseListings_NullPriceWhenNoPriceNode()
    {
        var doc = LoadFixture("sample_page.html");

        var results = _parser.ParseListings(doc);

        results[4].Price.Should().BeNull();
    }

    [Fact]
    public void ParseListings_ExtractsFullUrl()
    {
        var doc = LoadFixture("sample_page.html");

        var results = _parser.ParseListings(doc);

        results[0].Url.Should().StartWith("https://www.olx.ua");
        results[0].Url.Should().Contain("ID105vA5");
    }

    [Fact]
    public void ParseListings_ExtractsCity()
    {
        var doc = LoadFixture("sample_page.html");

        var results = _parser.ParseListings(doc);

        results.Should().AllSatisfy(l => l.City.Should().Be("Івано-Франківськ"));
    }

    [Fact]
    public void ParseListings_ExtractsThumbnailUrl()
    {
        var doc = LoadFixture("sample_page.html");

        var results = _parser.ParseListings(doc);

        results[0].ThumbnailUrl.Should().NotBeNullOrEmpty();
        results[0].ThumbnailUrl.Should().Contain("olxcdn.com");
    }

    [Fact]
    public void ParseListings_NullThumbnailWhenNoImage()
    {
        var doc = LoadFixture("sample_page.html");

        var results = _parser.ParseListings(doc);

        // Listing 3 (index 2) has no img tag
        results[2].ThumbnailUrl.Should().BeNull();
    }

    [Fact]
    public void HasNextPage_TrueWhenPaginationForwardExists()
    {
        var doc = LoadFixture("sample_page.html");

        _parser.HasNextPage(doc).Should().BeTrue();
    }

    [Fact]
    public void HasNextPage_FalseOnLastPage()
    {
        var doc = LoadFixture("last_page.html");

        _parser.HasNextPage(doc).Should().BeFalse();
    }

    [Fact]
    public void ParseListings_EmptyWhenNoCards()
    {
        var doc = new HtmlDocument();
        doc.LoadHtml("<html><body><p>No listings</p></body></html>");

        var results = _parser.ParseListings(doc);

        results.Should().BeEmpty();
    }

    [Fact]
    public void ParseListings_DeduplicatesOnSameExternalId()
    {
        var html = @"<html><body>
          <div data-cy='l-card'>
            <a href='/d/uk/obyavlenie/test-IDabc123.html'><h6>Title A</h6></a>
            <p data-testid='ad-price'>10 000 грн</p>
            <p data-testid='location-date'>Івано-Франківськ - Сьогодні о 10:00</p>
          </div>
          <div data-cy='l-card'>
            <a href='/d/uk/obyavlenie/test-IDabc123.html'><h6>Title A duplicate</h6></a>
            <p data-testid='ad-price'>10 000 грн</p>
            <p data-testid='location-date'>Івано-Франківськ - Сьогодні о 10:00</p>
          </div>
        </body></html>";

        var doc = new HtmlDocument();
        doc.LoadHtml(html);

        // Parser itself returns both — dedup is done by OlxScraperService
        var results = _parser.ParseListings(doc);
        results.Should().HaveCount(2); // parser doesn't dedup, scraper does

        var unique = results.GroupBy(l => l.ExternalId).Select(g => g.First()).ToList();
        unique.Should().HaveCount(1);
    }
}
