using GenericParserApi.Services;
using Xunit;

namespace GenericParserApi.Tests;

public class ContentParserTests
{
    private readonly ContentParser _parser = new(new IContentTypeParser[] { new CsvParser(), new InternalJsonParser() });

    private static string ToBase64(string text) => Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(text));

    [Fact]
    public void Parse_ValidCsvType_DecodesAndParses()
    {
        var result = _parser.Parse("CSV", ToBase64("Name,Age\nMarek,30"));

        Assert.True(result.Success);
        Assert.Equal(1, result.ProcessedCount);
    }

    [Fact]
    public void Parse_TypeIsCaseInsensitive()
    {
        var result = _parser.Parse("csv", ToBase64("Name,Age\nMarek,30"));

        Assert.True(result.Success);
    }

    [Fact]
    public void Parse_ValidInternalJsonType_DecodesAndParses()
    {
        var result = _parser.Parse("INTERNAL_JSON", ToBase64("""{"name":"Marek"}"""));

        Assert.True(result.Success);
    }

    [Fact]
    public void Parse_UnsupportedType_ReturnsCleanFailureWithoutThrowing()
    {
        var result = _parser.Parse("XML", ToBase64("irrelevant"));

        Assert.False(result.Success);
        Assert.Contains("Unsupported content type", result.Message);
    }

    [Fact]
    public void Parse_InvalidBase64_ReturnsCleanFailure()
    {
        var result = _parser.Parse("CSV", "!!!not-base64!!!");

        Assert.False(result.Success);
        Assert.Contains("Base64", result.Message);
    }

    [Fact]
    public void Parse_EmptyContent_ReturnsFailure()
    {
        var result = _parser.Parse("CSV", "");

        Assert.False(result.Success);
    }

    [Fact]
    public void Parse_ContentExceedingMaxSize_ReturnsFailure()
    {
        var oversized = new string('A', 5_000_001);

        var result = _parser.Parse("CSV", oversized);

        Assert.False(result.Success);
        Assert.Contains("maximum allowed size", result.Message);
    }
}
