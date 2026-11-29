using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace SubscriptionValidation.Tests;

public sealed class SubscriptionValidationContracts
{
    [Fact]
    public async Task PropertyValidationProducesProblemDetails()
    {
        using var application = new WebApplicationFactory<Program>();
        using var client = application.CreateClient();

        using var response = await client.PostAsJsonAsync("/subscriptions", new
        {
            Email = "invalid",
            Plan = "unsupported",
            Seats = 0
        });

        var errors = await ReadErrors(response);
        Assert.True(errors.TryGetProperty("Email", out _));
        Assert.True(errors.TryGetProperty("Plan", out _));
        Assert.True(errors.TryGetProperty("Seats", out _));
    }

    [Fact]
    public async Task CrossFieldValidationDoesNotAllocateASubscription()
    {
        using var application = new WebApplicationFactory<Program>();
        using var client = application.CreateClient();

        using var response = await client.PostAsJsonAsync("/subscriptions", new
        {
            Email = "reader@example.test",
            Plan = "starter",
            Seats = 4
        });

        var errors = await ReadErrors(response);
        Assert.Equal("The starter plan allows up to three seats.", errors.GetProperty("Seats")[0].GetString());
        using var lookup = await client.GetAsync("/subscriptions/1");
        Assert.Equal(HttpStatusCode.NotFound, lookup.StatusCode);
    }

    [Fact]
    public async Task ValidInputPersistsAReceiptAndReturnsItsLocation()
    {
        using var application = new WebApplicationFactory<Program>();
        using var client = application.CreateClient();

        using var response = await client.PostAsJsonAsync("/subscriptions", new
        {
            Email = "reader@example.test",
            Plan = "team",
            Seats = 4
        });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal("/subscriptions/1", response.Headers.Location?.OriginalString);
        var receipt = new SubscriptionReceipt(1, "team", 4);
        Assert.Equal(receipt, await response.Content.ReadFromJsonAsync<SubscriptionReceipt>());
        Assert.Equal(receipt, await client.GetFromJsonAsync<SubscriptionReceipt>(response.Headers.Location));
    }

    private static async Task<JsonElement> ReadErrors(HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(400, problem.GetProperty("status").GetInt32());
        Assert.False(string.IsNullOrWhiteSpace(problem.GetProperty("traceId").GetString()));
        return problem.GetProperty("errors");
    }
}
