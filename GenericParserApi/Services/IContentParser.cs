using GenericParserApi.Models;

namespace GenericParserApi.Services;

public interface IContentParser
{
    ParseContentResponse Parse(string type, string base64Content);
}
