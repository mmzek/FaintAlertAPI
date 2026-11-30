using FaintAlertAPI.Data;
using Microsoft.EntityFrameworkCore;

namespace FaintAlertAPI.Services;

/// <summary>
/// Background job that once a day deletes risk and fall alerts older than one year.
/// GDPR art. 5(1)(e) storage limitation: health data is not kept longer than needed (see docs/adr/0001).
/// </summary>
public sealed class DataRetentionService(
    IServiceScopeFactory scopeFactory,
    ILogger<DataRetentionService> logger) : BackgroundService
{
    private static readonly TimeSpan RetentionPeriod = TimeSpan.FromDays(365);
    private static readonly TimeSpan RunInterval = TimeSpan.FromDays(1);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // first purge runs right at startup, then once per RunInterval
        using var timer = new PeriodicTimer(RunInterval);
        do
        {
            try
            {
                await PurgeAsync(stoppingToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                // a failed run must not kill the host; next tick retries
                logger.LogError(ex, "Data retention purge failed.");
            }
        }
        while (await timer.WaitForNextTickAsync(stoppingToken));
    }

    private async Task PurgeAsync(CancellationToken ct)
    {
        var cutoff = DateTimeOffset.UtcNow - RetentionPeriod;

        // DbContext is scoped, a BackgroundService is a singleton, so each run gets its own scope
        await using var scope = scopeFactory.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<FaintAlertDbContext>();

        var riskDeleted = await context.RiskAlerts
            .Where(alert => alert.OccurredAt < cutoff)
            .ExecuteDeleteAsync(ct);

        // RiskAlerts.FallAlertId has ON DELETE SET NULL, so remaining risk alerts are not affected
        var fallDeleted = await context.FallAlerts
            .Where(fall => fall.OccurredAt < cutoff)
            .ExecuteDeleteAsync(ct);

        var minutesDeleted = await context.MinuteSummaries
            .Where(minute => minute.MinuteStart < cutoff)
            .ExecuteDeleteAsync(ct);

        logger.LogInformation(
            "Retention purge removed {RiskAlerts} risk alerts, {FallAlerts} fall alerts and {Minutes} minutes.",
            riskDeleted, fallDeleted, minutesDeleted);
    }
}
