var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRequestTimeouts(options => options.AddPolicy("report", TimeSpan.FromSeconds(1)));
builder.Services.AddSingleton<ReportGenerator>();

var app = builder.Build();
app.UseRouting();
app.UseRequestTimeouts();

app.MapGet("/report", async Task<IResult> (int? delayMs, ReportGenerator reports, CancellationToken cancellationToken) =>
{
    var duration = delayMs ?? 100;
    if (duration is < 0 or > 5000)
    {
        return TypedResults.BadRequest("delayMs must be between 0 and 5000.");
    }

    var report = await reports.GenerateAsync(duration, cancellationToken);
    return TypedResults.Ok(report);
}).WithRequestTimeout("report");

app.Run();

public partial class Program;
