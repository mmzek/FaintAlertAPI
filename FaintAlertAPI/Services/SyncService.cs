using System.ComponentModel.DataAnnotations;
using FaintAlertAPI.Data;
using FaintAlertAPI.DTOs.FallAlert;
using FaintAlertAPI.DTOs.RiskAlert;
using FaintAlertAPI.DTOs.Sync;
using FaintAlertAPI.Enums;
using Microsoft.EntityFrameworkCore;

namespace FaintAlertAPI.Services;

/// <summary>
/// Stores batches forwarded by the phone (minutes, risk alerts, falls) and returns the history for the app screens.
/// Saving is idempotent, so the phone can safely send the same batch again after a failed attempt.
/// </summary>
public sealed class SyncService(
    FaintAlertDbContext context,
    RiskAlertsService riskAlerts,
    FallAlertsService fallAlerts,
    ILogger<SyncService> logger)
{
    // risk alerts from this period before a fall are linked to it
    private static readonly TimeSpan FallLinkWindow = TimeSpan.FromMinutes(30);

    public async Task SaveAsync(Guid userId, SyncRequestDto dto, CancellationToken ct)
    {
        await SaveMinutesAsync(userId, dto.Minutes, ct);

        // alerts before falls, so a fall from the same batch can be linked to them
        foreach (var alert in dto.RiskAlerts)
        {
            if (!IsValid(alert))
            {
                logger.LogWarning("Skipped invalid risk alert {Id}.", alert.Id);
                continue;
            }

            var result = await riskAlerts.CreateAsync(userId, alert, ct);
            if (!result.IsSuccess)
            {
                logger.LogWarning("Risk alert {Id} not saved: {Error}", alert.Id, result.Error.Message);
            }
        }

        foreach (var fall in dto.FallAlerts)
        {
            if (!IsValid(fall))
            {
                logger.LogWarning("Skipped invalid fall alert {Id}.", fall.Id);
                continue;
            }

            await SaveFallAsync(userId, fall, ct);
        }
    }

    public async Task<HistoryDto> GetHistoryAsync(
        Guid userId, DateTimeOffset? from, DateTimeOffset? to, CancellationToken ct)
    {
        var minutes = context.MinuteSummaries.AsNoTracking().Where(m => m.UserId == userId);
        if (from.HasValue)
        {
            var fromUtc = from.Value.ToUniversalTime();
            minutes = minutes.Where(m => m.MinuteStart >= fromUtc);
        }

        if (to.HasValue)
        {
            var toUtc = to.Value.ToUniversalTime();
            minutes = minutes.Where(m => m.MinuteStart <= toUtc);
        }

        return new HistoryDto(
            await minutes
                .OrderBy(m => m.MinuteStart)
                .Select(m => new MinuteSummaryDto(m.MinuteStart, m.HrMedian, m.Rmssd, m.RiskLevel))
                .ToListAsync(ct),
            await riskAlerts.GetHistoryAsync(userId, from, to, ct),
            await fallAlerts.GetHistoryAsync(userId, from, to, ct));
    }

    // a minute sent again overwrites the stored one
    private async Task SaveMinutesAsync(Guid userId, IReadOnlyCollection<MinuteSummaryDto> minutes, CancellationToken ct)
    {
        var valid = minutes
            .Where(m => m.RiskLevel.Length is > 0 and <= MinuteSummary.RiskLevelMaxLength)
            .DistinctBy(m => m.MinuteStart.ToUniversalTime())
            .ToList();
        if (valid.Count == 0)
        {
            return;
        }

        var starts = valid.Select(m => m.MinuteStart.ToUniversalTime()).ToList();
        var stored = await context.MinuteSummaries
            .Where(m => m.UserId == userId && starts.Contains(m.MinuteStart))
            .ToDictionaryAsync(m => m.MinuteStart, ct);

        foreach (var dto in valid)
        {
            var start = dto.MinuteStart.ToUniversalTime();
            if (!stored.TryGetValue(start, out var minute))
            {
                minute = new MinuteSummary { UserId = userId, MinuteStart = start };
                context.MinuteSummaries.Add(minute);
            }

            minute.HrMedian = dto.HrMedian;
            minute.Rmssd = dto.Rmssd;
            minute.RiskLevel = dto.RiskLevel;
        }

        await context.SaveChangesAsync(ct);
    }

    private async Task SaveFallAsync(Guid userId, CreateFallAlertDto fall, CancellationToken ct)
    {
        var occurredAt = fall.OccurredAt!.Value.ToUniversalTime();
        var linkFrom = occurredAt - FallLinkWindow;
        fall.RiskAlertIds = await context.RiskAlerts
            .Where(alert => alert.UserId == userId
                && alert.FallAlertId == null
                && alert.OccurredAt >= linkFrom
                && alert.OccurredAt <= occurredAt)
            .Select(alert => alert.Id)
            .ToListAsync(ct);

        var result = await fallAlerts.CreateAsync(userId, fall, ct);
        if (!result.IsSuccess)
        {
            logger.LogWarning("Fall alert {Id} not saved: {Error}", fall.Id, result.Error.Message);
            return;
        }

        var linkedIds = fall.RiskAlertIds.ToList();
        if (!result.Value.IsNew || linkedIds.Count == 0)
        {
            return;
        }

        // "I'm fine" on the watch = the alerts were a false alarm, no reaction = confirmed
        var response = fall.IsCancelledByUser ? UserResponse.Dismissed : UserResponse.Confirmed;
        await context.RiskAlerts
            .Where(alert => linkedIds.Contains(alert.Id))
            .ExecuteUpdateAsync(set => set.SetProperty(alert => alert.UserResponse, response), ct);
    }

    // same rules as the [Required]/[Range] attributes on the DTOs
    private static bool IsValid(object dto) =>
        Validator.TryValidateObject(dto, new ValidationContext(dto), null, validateAllProperties: true)
        && dto switch
        {
            CreateRiskAlertDto alert => alert.Id != Guid.Empty,
            CreateFallAlertDto fall => fall.Id != Guid.Empty,
            _ => true,
        };
}
