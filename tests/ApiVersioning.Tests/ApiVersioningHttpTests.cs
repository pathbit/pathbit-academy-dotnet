using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace ApiVersioning.Tests;

public class ApiVersioningHttpTests
{
    [Fact]
    public async Task VersionedRoutesSelectTheirContractsAndReportDeprecation()
    {
        using var factory = new WebApplicationFactory<ConfigureSwaggerOptions>();
        using var client = factory.CreateClient();
        using var v1 = await client.GetAsync("/api/v1/customers/1");
        using var v2 = await client.GetAsync("/api/v2/customers/1");
        using var unknownVersion = await client.GetAsync("/api/v3/users");

        Assert.Equal(HttpStatusCode.OK, v1.StatusCode);
        Assert.Equal(HttpStatusCode.OK, v2.StatusCode);
        Assert.Contains("1.0", v1.Headers.GetValues("api-deprecated-versions"));
        Assert.Contains("2.0", v2.Headers.GetValues("api-supported-versions"));

        using var v1Body = await JsonDocument.ParseAsync(await v1.Content.ReadAsStreamAsync());
        using var v2Body = await JsonDocument.ParseAsync(await v2.Content.ReadAsStreamAsync());
        Assert.Equal(JsonValueKind.String, v1Body.RootElement.GetProperty("document").ValueKind);
        Assert.Equal(JsonValueKind.Number, v2Body.RootElement.GetProperty("document").ValueKind);

        Assert.Equal(HttpStatusCode.BadRequest, unknownVersion.StatusCode);
        using var error = await JsonDocument.ParseAsync(await unknownVersion.Content.ReadAsStreamAsync());
        Assert.Equal("UnsupportedApiVersion", error.RootElement.GetProperty("error").GetProperty("code").GetString());
    }

    [Theory]
    [InlineData("v1", "/api/v1/users/{id}", "/api/v2/users/id/{id}")]
    [InlineData("v2", "/api/v2/users/id/{id}", "/api/v1/users/{id}")]
    public async Task SwaggerListsOnlyTheRoutesForItsVersion(string version, string expected, string other)
    {
        using var factory = new WebApplicationFactory<ConfigureSwaggerOptions>();
        using var client = factory.CreateClient();
        await using var body = await client.GetStreamAsync($"/swagger/{version}/swagger.json");
        using var document = await JsonDocument.ParseAsync(body);

        var paths = document.RootElement.GetProperty("paths");
        Assert.True(paths.TryGetProperty(expected, out _));
        Assert.False(paths.TryGetProperty(other, out _));
    }
}
