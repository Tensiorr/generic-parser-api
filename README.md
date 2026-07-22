# GenericParserApi

Generyczny endpoint HTTP, który przyjmuje dane zakodowane w Base64 (CSV albo JSON) i zwraca je sparsowane do jednej, wspólnej struktury JSON.

## Uruchomienie

```
dotnet run --project GenericParserApi
```

API startuje na `http://localhost:5020`

## Testy

```
dotnet test
```

Zawiera testy jednostkowe parserów (`CsvParser`, `InternalJsonParser`, `ContentParser`) oraz testy integracyjne endpointu przez `WebApplicationFactory<Program>`

## Endpoint

`POST /api/v1/parse-content`, nagłówek `Content-Type: application/json` (inny content-type → `415`).

```json
{
  "type": "CSV" | "INTERNAL_JSON",
  "content": "base64..."
}
```

`type` jest walidowany case-insensitive (`"csv"` działa tak samo jak `"CSV"`). Nieznana wartość, zły Base64 czy błędnie zbudowany JSON w body zwracają `400` z tym samym kształtem odpowiedzi co sukces - nigdy stack trace'em:

```json
{ "success": false, "message": "...", "processedCount": 0, "processedContent": null }
```

## Architektura

- `ParseEndpoints` - czyta body ręcznie (`HttpRequest.ReadFromJsonAsync`) w try/catch, żeby błędny JSON w body kończył się zwykłym `400` z naszym kontraktem JSON, a nie stack trace'em. Zły `Content-Type` (inny niż `application/json`) jest odrzucany wcześniej przez sam framework (`415`) dzięki `.Accepts<T>("application/json")`.
- `ContentParser` - waliduje `type` przez `Enum.TryParse` (case-insensitive), pilnuje limitu rozmiaru `content`, dekoduje Base64 i deleguje do właściwego parsera.
- `IContentTypeParser` - strategia per format (`CsvParser`, `InternalJsonParser`), zarejestrowana w DI jako `IEnumerable<IContentTypeParser>` i zmapowana po `Type` na słownik. Dodanie nowego formatu = nowa klasa implementująca interfejs + jedna linia rejestracji w `Program.cs`, bez zmian w `ContentParser`.