using GenericParserApi.Models;
using GenericParserApi.Services;

namespace GenericParserApi.Endpoints;

public static class ParseEndpoints
{
    public static void MapParseEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost("/api/v1/parse-content", async (HttpRequest httpRequest, IContentParser parser) =>
        {
            ParseContentRequest? request;

            try
            {
                request = await httpRequest.ReadFromJsonAsync<ParseContentRequest>();
            }
            catch (Exception)
            {
                return Results.BadRequest(new ParseContentResponse(false, "Request body must be valid JSON with 'type' and 'content' fields.", 0, null));
            }

            if (request is null)
            {
                return Results.BadRequest(new ParseContentResponse(false, "Request body is required.", 0, null));
            }

            var response = parser.Parse(request.Type, request.Content);

            return response.Success ? Results.Ok(response) : Results.BadRequest(response);
        })
        .Accepts<ParseContentRequest>("application/json")
        .Produces<ParseContentResponse>(StatusCodes.Status200OK)
        .Produces<ParseContentResponse>(StatusCodes.Status400BadRequest);
    }
}
