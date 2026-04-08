using FluentAssertions;
using OLX.Parser.Http;
using Xunit;

namespace OLX.Parser.Tests;

public class OlxHttpClientTests
{
    [Theory]
    [InlineData("https://www.olx.ua/uk/kvartiry/", 1, "https://www.olx.ua/uk/kvartiry/")]
    [InlineData("https://www.olx.ua/uk/kvartiry/", 2, "https://www.olx.ua/uk/kvartiry/?page=2")]
    [InlineData("https://www.olx.ua/uk/kvartiry/", 5, "https://www.olx.ua/uk/kvartiry/?page=5")]
    [InlineData("https://www.olx.ua/uk/kvartiry/?currency=UAH", 2, "https://www.olx.ua/uk/kvartiry/?currency=UAH&page=2")]
    [InlineData("https://www.olx.ua/uk/kvartiry/?currency=UAH", 1, "https://www.olx.ua/uk/kvartiry/?currency=UAH")]
    public void BuildPageUrl_ReturnsCorrectUrl(string baseUrl, int page, string expected)
    {
        var result = OlxHttpClient.BuildPageUrl(baseUrl, page);

        result.Should().Be(expected);
    }
}
