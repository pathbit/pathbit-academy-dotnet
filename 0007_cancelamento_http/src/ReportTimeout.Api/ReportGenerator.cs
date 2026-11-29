public sealed class ReportGenerator(ILogger<ReportGenerator> logger)
{
    public async Task<ReportSummary> GenerateAsync(int delayMs, CancellationToken cancellationToken)
    {
        try
        {
            await Task.Delay(delayMs, cancellationToken);
            return new ReportSummary(12, 3);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            logger.LogInformation("Report generation canceled.");
            throw;
        }
    }
}

public sealed record ReportSummary(int Completed, int Pending);
