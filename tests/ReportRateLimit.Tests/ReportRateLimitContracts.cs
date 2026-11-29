using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;

namespace ReportRateLimit.Tests;

public sealed class ReportRateLimitContracts
{
    [Fact]
    public async Task ThirdRequestInAWindowReturnsRetryAfter()
    {
        using var application = new WebApplicationFactory<Program>();
        using var client = application.CreateClient();

        using var first = await client.GetAsync("/reports/sales");
        using var second = await client.GetAsync("/reports/sales");
        using var rejected = await client.GetAsync("/reports/sales");

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.OK, second.StatusCode);
        Assert.Equal(HttpStatusCode.TooManyRequests, rejected.StatusCode);
        var retryAfter = Assert.IsType<TimeSpan>(rejected.Headers.RetryAfter?.Delta);
        Assert.InRange(retryAfter, TimeSpan.Zero, TimeSpan.FromSeconds(30));
    }

    [Fact]
    public async Task RejectedReportDoesNotUseOtherEndpointPermits()
    {
        using var application = new WebApplicationFactory<Program>();
        using var client = application.CreateClient();

        using var first = await client.GetAsync("/reports/sales");
        using var second = await client.GetAsync("/reports/sales");
        using var rejected = await client.GetAsync("/reports/sales");

        using var inventory = await client.GetAsync("/reports/inventory");
        using var about = await client.GetAsync("/about");

        Assert.Equal(HttpStatusCode.TooManyRequests, rejected.StatusCode);
        Assert.Equal(HttpStatusCode.OK, inventory.StatusCode);
        Assert.Equal(HttpStatusCode.OK, about.StatusCode);
    }
}
