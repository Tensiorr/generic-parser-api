using System.Net;
using System.Net.Http.Json;
using System.Text;
using GenericParserApi.Models;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace GenericParserApi.Tests;

public class ParseContentEndpointTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public ParseContentEndpointTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    private static string ToBase64(string text) => Convert.ToBase64String(Encoding.UTF8.GetBytes(text));

    [Fact]
    public async Task PostParseContent_ValidCsv_Returns200WithParsedRows()
    {
        var response = await _client.PostAsJsonAsync("/api/v1/parse-content", new
        {
            type = "CSV",
            content = ToBase64("Name,Age\nMarek,30\nAnna,25")
        });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<ParseContentResponse>();
        Assert.True(body!.Success);
        Assert.Equal(2, body.ProcessedCount);
    }

    [Fact]
    public async Task PostParseContent_UnsupportedType_Returns400WithCleanJsonBody()
    {
        var response = await _client.PostAsJsonAsync("/api/v1/parse-content", new
        {
            type = "XML",
            content = ToBase64("irrelevant")
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<ParseContentResponse>();
        Assert.False(body!.Success);
        Assert.Contains("Unsupported content type", body.Message);
    }

    [Fact]
    public async Task PostParseContent_WrongContentType_Returns415()
    {
        var content = new StringContent("""{"type":"CSV","content":"aGVsbG8="}""", Encoding.UTF8, "text/plain");

        var response = await _client.PostAsync("/api/v1/parse-content", content);

        Assert.Equal(HttpStatusCode.UnsupportedMediaType, response.StatusCode);
    }

    [Fact]
    public async Task PostParseContent_MalformedJsonBody_Returns400WithCleanJsonBody_NotStackTrace()
    {
        var content = new StringContent("{not valid json", Encoding.UTF8, "application/json");

        var response = await _client.PostAsync("/api/v1/parse-content", content);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var text = await response.Content.ReadAsStringAsync();
        Assert.DoesNotContain("at System.Text.Json", text);

        var body = await response.Content.ReadFromJsonAsync<ParseContentResponse>();
        Assert.False(body!.Success);
    }

    [Fact]
    public async Task PostParseContent_InvalidBase64_Returns400()
    {
        var response = await _client.PostAsJsonAsync("/api/v1/parse-content", new
        {
            type = "CSV",
            content = "!!!not-base64!!!"
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task PostParseContent_LowercaseType_IsAcceptedCaseInsensitively()
    {
        var response = await _client.PostAsJsonAsync("/api/v1/parse-content", new
        {
            type = "csv",
            content = ToBase64("Name,Age\nMarek,30")
        });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}
