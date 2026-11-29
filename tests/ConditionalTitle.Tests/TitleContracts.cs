using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;

public class TitleContracts
{
    [Fact]
    public async Task OnlyOneUpdateWithTheSameRevisionIsAccepted()
    {
        using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();
        using var original = await client.GetAsync("/document");
        var etag = original.Headers.ETag!.ToString();
        var firstTask = Update(client, "First edit", etag);
        var secondTask = Update(client, "Second edit", etag);
        await Task.WhenAll(firstTask, secondTask);
        using var first = await firstTask;
        using var second = await secondTask;

        var accepted = Assert.Single(new[] { first, second }, result => result.IsSuccessStatusCode);
        Assert.Single(new[] { first, second }, result => result.StatusCode == HttpStatusCode.PreconditionFailed);
        var final = await client.GetFromJsonAsync<Document>("/document");
        Assert.Equal(2, final!.Revision);
        Assert.Equal(accepted == first ? "First edit" : "Second edit", final.Title);
    }

    [Fact]
    public async Task MissingMalformedAndWeakPreconditionsDoNotChangeTheRecord()
    {
        using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();
        using var initial = await client.GetAsync("/document");
        var etag = initial.Headers.ETag!.ToString();
        using var missing = await Update(client, "Edit", null);
        using var malformed = await Update(client, "Edit", "missing-quotes");
        using var weak = await Update(client, "Edit", $"W/{etag}");
        using var wildcardInList = await Update(client, "Edit", $"*, {etag}");

        Assert.Equal((HttpStatusCode)428, missing.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, malformed.StatusCode);
        Assert.Equal(HttpStatusCode.PreconditionFailed, weak.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, wildcardInList.StatusCode);
        Assert.Equal(1, (await client.GetFromJsonAsync<Document>("/document"))!.Revision);
    }

    [Theory]
    [InlineData("\"old\", \"revision-1\"")]
    [InlineData("*")]
    public async Task ValidListAndWildcardAreAccepted(string etag)
    {
        using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();
        using var response = await Update(client, "Edited", etag);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("\"revision-2\"", response.Headers.ETag!.ToString());
    }

    private static async Task<HttpResponseMessage> Update(HttpClient client, string title, string? etag)
    {
        using var request = new HttpRequestMessage(HttpMethod.Put, "/document")
        {
            Content = JsonContent.Create(new { title })
        };
        if (etag is not null)
        {
            request.Headers.TryAddWithoutValidation("If-Match", etag);
        }
        return await client.SendAsync(request);
    }
}
