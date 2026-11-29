using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;

public class OrderContracts
{
    [Fact]
    public async Task ConcurrentRetriesShareOneOrder()
    {
        using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();
        var responses = await Task.WhenAll(Enumerable.Range(0, 8).Select(_ => Send(client, "order-42", 2)));

        try
        {
            Assert.All(responses, response => Assert.Equal(HttpStatusCode.Created, response.StatusCode));
            Assert.All(responses, response => Assert.Equal("/orders/1", response.Headers.Location!.ToString()));
            Assert.Equal(7, responses.Count(response => response.Headers.Contains("Idempotency-Replayed")));
            using var missing = await client.GetAsync("/orders/2");
            Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        }
        finally
        {
            foreach (var response in responses)
            {
                response.Dispose();
            }
        }
    }

    [Fact]
    public async Task AKeyCannotCreateAnOrderWithDifferentInputs()
    {
        using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();
        using var initial = await Send(client, "order-42", 2);
        using var conflict = await Send(client, "order-42", 3);
        using var accepted = await Send(client, "order-43", 3);

        Assert.Equal(HttpStatusCode.Created, initial.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, conflict.StatusCode);
        Assert.Equal(HttpStatusCode.Created, accepted.StatusCode);
        Assert.Equal("/orders/2", accepted.Headers.Location!.ToString());
    }

    [Fact]
    public async Task InvalidInputDoesNotClaimTheKey()
    {
        using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();
        using var invalid = await Send(client, "order-42", 0);
        using var accepted = await Send(client, "order-42", 2);

        Assert.Equal(HttpStatusCode.BadRequest, invalid.StatusCode);
        Assert.Equal("/orders/1", accepted.Headers.Location!.ToString());
        Assert.False(accepted.Headers.Contains("Idempotency-Replayed"));
    }

    private static async Task<HttpResponseMessage> Send(HttpClient client, string key, int quantity)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, "/orders")
        {
            Content = JsonContent.Create(new { item = "book", quantity })
        };
        request.Headers.Add("Idempotency-Key", key);
        return await client.SendAsync(request);
    }
}
