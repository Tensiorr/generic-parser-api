using System.Text;
using GenericParserApi.Models;

namespace GenericParserApi.Services;

public class ContentParser : IContentParser
{
    private const int MaxBase64Length = 5_000_000;

    private readonly IReadOnlyDictionary<ContentType, IContentTypeParser> _parsers;

    public ContentParser(IEnumerable<IContentTypeParser> parsers)
    {
        _parsers = parsers.ToDictionary(p => p.Type);
    }

    public ParseContentResponse Parse(string type, string base64Content)
    {
        if (!Enum.TryParse<ContentType>(type, ignoreCase: true, out var contentType) ||
            !_parsers.TryGetValue(contentType, out var parser))
        {
            return new ParseContentResponse(false, $"Unsupported content type: '{type}'.", 0, null);
        }

        if (string.IsNullOrWhiteSpace(base64Content))
        {
            return new ParseContentResponse(false, "Content is required.", 0, null);
        }

        if (base64Content.Length > MaxBase64Length)
        {
            return new ParseContentResponse(false, "Content exceeds the maximum allowed size.", 0, null);
        }

        byte[] contentBytes;
        try
        {
            contentBytes = Convert.FromBase64String(base64Content);
        }
        catch (FormatException)
        {
            return new ParseContentResponse(false, "Content is not a valid Base64 string.", 0, null);
        }

        var contentText = Encoding.UTF8.GetString(contentBytes);

        return parser.Parse(contentText);
    }
}
