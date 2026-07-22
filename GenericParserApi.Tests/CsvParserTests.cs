using GenericParserApi.Services;
using Xunit;

namespace GenericParserApi.Tests;

public class CsvParserTests
{
    private readonly CsvParser _parser = new();

    [Fact]
    public void Parse_ValidCsv_ReturnsExpectedRows()
    {
        var result = _parser.Parse("Name,Age\nMarek,30\nAnna,25");

        Assert.True(result.Success);
        Assert.Equal(2, result.ProcessedCount);
        Assert.Equal("Marek", result.ProcessedContent!.ElementAt(0)["Name"]);
        Assert.Equal("30", result.ProcessedContent!.ElementAt(0)["Age"]);
    }

    [Fact]
    public void Parse_QuotedFieldWithComma_IsKeptAsSingleValue()
    {
        var result = _parser.Parse("Name,City\n\"Kowalski, Jan\",Warsaw");

        Assert.True(result.Success);
        Assert.Equal("Kowalski, Jan", result.ProcessedContent!.Single()["Name"]);
    }

    [Fact]
    public void Parse_EscapedQuotesInsideQuotedField_AreUnescaped()
    {
        var result = _parser.Parse("Name,Quote\nMarek,\"He said \"\"hi\"\"\"");

        Assert.True(result.Success);
        Assert.Equal("He said \"hi\"", result.ProcessedContent!.Single()["Quote"]);
    }

    [Fact]
    public void Parse_EmptyContent_ReturnsFailure()
    {
        var result = _parser.Parse("");

        Assert.False(result.Success);
        Assert.Equal(0, result.ProcessedCount);
    }

    [Fact]
    public void Parse_OnlyHeaderRow_ReturnsFailure()
    {
        var result = _parser.Parse("Name,Age");

        Assert.False(result.Success);
    }

    [Fact]
    public void Parse_DuplicateHeaders_ReturnsFailure()
    {
        var result = _parser.Parse("Name,Name\nMarek,Kowalski");

        Assert.False(result.Success);
    }

    [Fact]
    public void Parse_MissingTrailingValues_FillsWithNull()
    {
        var result = _parser.Parse("Name,Age,City\nMarek,30");

        Assert.True(result.Success);
        Assert.Null(result.ProcessedContent!.Single()["City"]);
    }
}
