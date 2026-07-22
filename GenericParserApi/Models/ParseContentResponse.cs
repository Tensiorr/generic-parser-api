namespace GenericParserApi.Models;

public record ParseContentResponse
(
    bool Success,
    string Message,
    int ProcessedCount,
    IEnumerable<Dictionary<string, object?>>? ProcessedContent
);
