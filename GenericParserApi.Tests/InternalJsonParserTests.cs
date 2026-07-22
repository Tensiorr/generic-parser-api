using GenericParserApi.Services;
using Xunit;

namespace GenericParserApi.Tests;

public class InternalJsonParserTests
{
    private readonly InternalJsonParser _parser = new();

    [Fact]
    public void Parse_SingleObject_ReturnsOneRow()
    {
        var result = _parser.Parse("""{"name":"Marek","age":30}""");

        Assert.True(result.Success);
        Assert.Equal(1, result.ProcessedCount);
        Assert.Equal("Marek", result.ProcessedContent!.Single()["name"]);
        Assert.Equal(30L, result.ProcessedContent!.Single()["age"]);
    }

    [Fact]
    public void Parse_ArrayOfObjects_ReturnsAllRows()
    {
        var result = _parser.Parse("""[{"name":"Marek"},{"name":"Anna"}]""");

        Assert.True(result.Success);
        Assert.Equal(2, result.ProcessedCount);
    }

    [Fact]
    public void Parse_NestedObjectsAndArrays_AreConvertedRecursively()
    {
        var result = _parser.Parse("""{"name":"Marek","tags":["a","b"],"address":{"city":"Warsaw"}}""");

        Assert.True(result.Success);
        var row = result.ProcessedContent!.Single();
        Assert.Equal(new List<object?> { "a", "b" }, row["tags"]);
        Assert.Equal("Warsaw", ((Dictionary<string, object?>)row["address"]!)["city"]);
    }

    [Fact]
    public void Parse_ArrayWithNonObjectItem_ReturnsFailure()
    {
        var result = _parser.Parse("""["not-an-object"]""");

        Assert.False(result.Success);
    }

    [Fact]
    public void Parse_ScalarJson_ReturnsFailure()
    {
        var result = _parser.Parse("42");

        Assert.False(result.Success);
    }

    [Fact]
    public void Parse_MalformedJson_ReturnsFailure()
    {
        var result = _parser.Parse("{not valid json");

        Assert.False(result.Success);
    }

    [Fact]
    public void Parse_EmptyContent_ReturnsFailure()
    {
        var result = _parser.Parse("   ");

        Assert.False(result.Success);
    }
}
