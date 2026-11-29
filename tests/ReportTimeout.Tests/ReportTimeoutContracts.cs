using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Logging.Abstractions;

namespace ReportTimeout.Tests;

public sealed class ReportTimeoutContracts
{
    [Fact]
    public async Task ReportFinishesWithinItsBudget()
    {
        using var application = new WebApplicationFactory<Program>();
        using var client = application.CreateClient();

        var report = await client.GetFromJsonAsync<ReportSummary>("/report?delayMs=0");

        Assert.Equal(new ReportSummary(12, 3), report);
    }

    [Fact]
    public async Task ReportOverItsBudgetReturnsGatewayTimeout()
    {
        using var application = new WebApplicationFactory<Program>();
        using var client = application.CreateClient();

        using var response = await client.GetAsync("/report?delayMs=5000");

        Assert.Equal(HttpStatusCode.GatewayTimeout, response.StatusCode);
    }

    [Fact]
    public async Task DelayOutsideTheLabRangeIsRejected()
    {
        using var application = new WebApplicationFactory<Program>();
        using var client = application.CreateClient();

        using var response = await client.GetAsync("/report?delayMs=-1");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GeneratorStopsWhenItsTokenIsCanceled()
    {
        var generator = new ReportGenerator(NullLogger<ReportGenerator>.Instance);
        using var cancellation = new CancellationTokenSource();
        var report = generator.GenerateAsync(Timeout.Infinite, cancellation.Token);

        cancellation.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            report.WaitAsync(TimeSpan.FromSeconds(5)));
    }
}
