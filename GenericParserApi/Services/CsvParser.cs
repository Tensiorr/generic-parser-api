using System.Text;
using GenericParserApi.Models;

namespace GenericParserApi.Services;

public class CsvParser : IContentTypeParser
{
    public ContentType Type => ContentType.CSV;

    public ParseContentResponse Parse(string content)
    {
        if (string.IsNullOrWhiteSpace(content))
        {
            return new ParseContentResponse(false, "CSV content is empty.", 0, null);
        }

        var lines = content.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);

        if (lines.Length < 2)
        {
            return new ParseContentResponse(false, "CSV must contain a header row and at least one data row.", 0, null);
        }

        var headers = SplitCsvLine(lines[0]);

        if (headers.Count == 0 || headers.Any(string.IsNullOrWhiteSpace))
        {
            return new ParseContentResponse(false, "CSV header row is invalid.", 0, null);
        }

        if (headers.Distinct().Count() != headers.Count)
        {
            return new ParseContentResponse(false, "CSV header contains duplicate column names.", 0, null);
        }

        var result = new List<Dictionary<string, object?>>();

        for (int i = 1; i < lines.Length; i++)
        {
            var values = SplitCsvLine(lines[i]);
            var dict = new Dictionary<string, object?>();

            for (int j = 0; j < headers.Count; j++)
            {
                dict[headers[j]] = values.Count > j ? values[j] : null;
            }

            result.Add(dict);
        }

        return new ParseContentResponse(true, "CSV parsed successfully.", result.Count, result);
    }
    private static List<string> SplitCsvLine(string line)
    {
        var values = new List<string>();
        var current = new StringBuilder();
        var inQuotes = false;

        for (int i = 0; i < line.Length; i++)
        {
            var c = line[i];

            if (inQuotes)
            {
                if (c == '"')
                {
                    if (i + 1 < line.Length && line[i + 1] == '"')
                    {
                        current.Append('"');
                        i++;
                    }
                    else
                    {
                        inQuotes = false;
                    }
                }
                else
                {
                    current.Append(c);
                }
            }
            else if (c == '"')
            {
                inQuotes = true;
            }
            else if (c == ',')
            {
                values.Add(current.ToString());
                current.Clear();
            }
            else
            {
                current.Append(c);
            }
        }

        values.Add(current.ToString());
        return values;
    }
}
