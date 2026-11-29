#:property PublishAot=false

using System.Net;
using System.Text.Json;

if (args.Length > 1 ||
    !Uri.TryCreate(args.FirstOrDefault() ?? "http://localhost:7000", UriKind.Absolute, out var endpoint) ||
    endpoint.Scheme is not ("http" or "https") ||
    !endpoint.IsLoopback ||
    endpoint.AbsolutePath != "/" ||
    endpoint.UserInfo.Length != 0 ||
    endpoint.Query.Length != 0 ||
    endpoint.Fragment.Length != 0)
{
    Console.Error.WriteLine("Use a URL HTTP ou HTTPS de loopback da API, como http://127.0.0.1:7000.");
    return 2;
}

using var client = new HttpClient(new HttpClientHandler { AllowAutoRedirect = false })
{
    BaseAddress = endpoint,
    Timeout = TimeSpan.FromSeconds(8)
};

try
{
    await Check("/api/v1/customers/1", HttpStatusCode.OK, (response, body) =>
    {
        Require(body.TryGetProperty("document", out var document) &&
            document.ValueKind == JsonValueKind.String && document.GetString() == "123.456.789-00",
            "document deve ser uma string formatada.");
        Require(HasVersion(response, "api-deprecated-versions", "1.0"), "v1 deve ser anunciada como deprecada.");
    });
    await Check("/api/v2/customers/1", HttpStatusCode.OK, (response, body) =>
    {
        Require(body.TryGetProperty("document", out var document) &&
            document.ValueKind == JsonValueKind.Number && document.TryGetInt64(out var number) && number == 12345678900,
            "document deve ser um inteiro de 64 bits.");
        Require(HasVersion(response, "api-supported-versions", "2.0"), "v2 deve ser anunciada como suportada.");
    });
    await Check("/api/v3/users", HttpStatusCode.BadRequest, (_, body) =>
        Require(body.GetProperty("error").GetProperty("code").GetString() == "UnsupportedApiVersion",
            "a v3 deve retornar UnsupportedApiVersion."));
    await CheckOpenApi("v1", "/api/v1/users/{id}", "CustomerModel", "string");
    await CheckOpenApi("v2", "/api/v2/users/id/{id}", "CustomerModelV2", "integer");
    return 0;
}
catch (InvalidOperationException error)
{
    Console.Error.WriteLine(error.Message);
    return 1;
}

async Task Check(string path, HttpStatusCode expected, Action<HttpResponseMessage, JsonElement> validate)
{
    try
    {
        using var response = await client.GetAsync(path);
        Require(response.StatusCode == expected, $"esperava HTTP {(int)expected}, recebeu {(int)response.StatusCode}.");
        using var body = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        validate(response, body.RootElement);
        Console.WriteLine($"{path} → {(int)response.StatusCode}");
    }
    catch (Exception error) when (error is HttpRequestException or TaskCanceledException or JsonException
        or InvalidOperationException or KeyNotFoundException)
    {
        throw new InvalidOperationException($"{path}: {error.Message}", error);
    }
}

Task CheckOpenApi(string version, string userPath, string customerSchema, string documentType) =>
    Check($"/swagger/{version}/swagger.json", HttpStatusCode.OK, (_response, body) =>
    {
        Require(body.GetProperty("paths").TryGetProperty(userPath, out var operation) &&
            operation.TryGetProperty("get", out _), $"operação GET {userPath} ausente no OpenAPI.");
        var schema = body.GetProperty("components").GetProperty("schemas").GetProperty(customerSchema);
        var document = schema.GetProperty("properties").GetProperty("document");
        Require(document.GetProperty("type").GetString() == documentType,
            $"o OpenAPI deve anunciar document como {documentType}.");
    });

static bool HasVersion(HttpResponseMessage response, string header, string version) =>
    response.Headers.TryGetValues(header, out var values) &&
    values.SelectMany(value => value.Split(',', StringSplitOptions.TrimEntries)).Contains(version);

static void Require(bool condition, string message)
{
    if (!condition)
        throw new InvalidOperationException(message);
}
