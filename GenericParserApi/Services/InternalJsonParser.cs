using System.Text.Json;
using GenericParserApi.Models;

namespace GenericParserApi.Services;

public class InternalJsonParser : IContentTypeParser
{
    public ContentType Type => ContentType.INTERNAL_JSON;

    public ParseContentResponse Parse(string content)
    {
        if (string.IsNullOrWhiteSpace(content))
        {
            return new ParseContentResponse(false, "JSON content is empty.", 0, null);
        }

        try
        {
            using var doc = JsonDocument.Parse(content);
            var root = doc.RootElement;

            var result = new List<Dictionary<string, object?>>();

            if (root.ValueKind == JsonValueKind.Array)
            {
                foreach (var element in root.EnumerateArray())
                {
                    if (element.ValueKind != JsonValueKind.Object)
                    {
                        return new ParseContentResponse(false, "Each item in the JSON array must be an object.", 0, null);
                    }

                    result.Add(ConvertElementToDictionary(element));
                }
            }
            else if (root.ValueKind == JsonValueKind.Object)
            {
                result.Add(ConvertElementToDictionary(root));
            }
            else
            {
                return new ParseContentResponse(false, "JSON must be an object or an array of objects.", 0, null);
            }

            return new ParseContentResponse(true, "JSON parsed successfully.", result.Count, result);
        }
        catch (JsonException ex)
        {
            return new ParseContentResponse(false, $"Invalid JSON format: {ex.Message}", 0, null);
        }
    }

    private static Dictionary<string, object?> ConvertElementToDictionary(JsonElement element)
    {
        var dict = new Dictionary<string, object?>();

        foreach (var property in element.EnumerateObject())
        {
            dict[property.Name] = ConvertJsonValue(property.Value);
        }

        return dict;
    }

    private static object? ConvertJsonValue(JsonElement value)
    {
        return value.ValueKind switch
        {
            JsonValueKind.String => value.GetString(),
            JsonValueKind.Number => value.TryGetInt64(out var l) ? (object)l : value.GetDouble(),
            JsonValueKind.True => true,
            JsonValueKind.False => false,
            JsonValueKind.Null => null,
            JsonValueKind.Object => ConvertElementToDictionary(value),
            JsonValueKind.Array => value.EnumerateArray().Select(ConvertJsonValue).ToList(),
            _ => value.ToString()
        };
    }
}
