using GenericParserApi.Endpoints;
using GenericParserApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddScoped<IContentParser, ContentParser>();
builder.Services.AddScoped<IContentTypeParser, CsvParser>();
builder.Services.AddScoped<IContentTypeParser, InternalJsonParser>();

var app = builder.Build();

app.MapParseEndpoints();

app.Run();

public partial class Program;
