using System.Globalization;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.OnRejected = (context, _) =>
    {
        if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
        {
            var seconds = Math.Ceiling(retryAfter.TotalSeconds);
            context.HttpContext.Response.Headers.RetryAfter = seconds.ToString(CultureInfo.InvariantCulture);
        }

        return ValueTask.CompletedTask;
    };

    options.AddPolicy("reports", context =>
    {
        var endpointName = context.GetEndpoint()?.Metadata.GetMetadata<IEndpointNameMetadata>()?.EndpointName;
        return RateLimitPartition.GetFixedWindowLimiter(endpointName ?? "reports", _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = 2,
            Window = TimeSpan.FromSeconds(30),
            QueueLimit = 0,
            AutoReplenishment = true
        });
    });
});

var app = builder.Build();
app.UseRouting();
app.UseRateLimiter();

foreach (var report in new[] { "sales", "inventory" })
{
    app.MapGet($"/reports/{report}", () => TypedResults.Ok(new { report }))
        .WithName(report)
        .RequireRateLimiting("reports");
}

app.MapGet("/about", () => TypedResults.Ok(new { name = "Reports" }));

app.Run();

public partial class Program;
