using GenericParserApi.Models;

namespace GenericParserApi.Services;

public interface IContentTypeParser
{
    ContentType Type { get; }

    ParseContentResponse Parse(string content);
}
