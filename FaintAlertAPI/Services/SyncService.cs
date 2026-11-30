using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using FaintAlertAPI.Data;
using FaintAlertAPI.DTOs.FallAlert;
using FaintAlertAPI.DTOs.RiskAlert;
using FaintAlertAPI.DTOs.Sync;
using FaintAlertAPI.Enums;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace FaintAlertAPI.Services;

/// <summary>
/// Stores batches forwarded by the phone (minutes, risk alerts, falls) and returns the history for the app screens.
/// Saving is idempotent, so the phone can safely send the same batch again after a failed attempt.
/// </summary>
public sealed class SyncService(
    FaintAlertDbContext context,
    RiskAlertsService riskAlerts,
    FallAlertsService fallAlerts,
    IOptions<JsonOptions> jsonOptions,
    ILogger<SyncService> logger)
{
    // risk alerts from this period before a fall are linked to it
    private static readonly TimeSpan FallLinkWindow = TimeSpan.FromMinutes(30);

    public async Task SaveAsync(Guid userId, SyncRequestDto dto, CancellationToken ct)
    {
        // "minutes": null etc. must not fail the whole batch
        var minutes = ReadItems<MinuteSummaryDto>(dto.Minutes, "minute");
        await SaveMinutesAsync(userId, minutes, ct);

        // alerts before falls, so a fall from the same batch can be linked to them
        foreach (var alert in ReadItems<CreateRiskAlertDto>(dto.RiskAlerts, "risk alert"))
        {
            if (!IsValid(alert))
            {
                logger.LogWarning("Skipped invalid risk alert {Id}.", alert?.Id);
                continue;
            }

            var result = await riskAlerts.CreateAsync(userId, alert, ct);
            if (!result.IsSuccess)
            {
                logger.LogWarning("Risk alert {Id} not saved: {Error}", alert.Id, result.Error.Message);
            }
        }

        foreach (var fall in ReadItems<CreateFallAlertDto>(dto.FallAlerts, "fall alert"))
        {
            if (!IsValid(fall))
            {
                logger.LogWarning("Skipped invalid fall alert {Id}.", fall?.Id);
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
    private async Task SaveMinutesAsync(Guid userId, IReadOnlyCollection<MinuteSummaryDto?> minutes, CancellationToken ct)
    {
        var valid = new List<MinuteSummaryDto>();
        foreach (var minute in minutes)
        {
            // null item, missing minuteStart or missing/too long riskLevel (the JSON body can contain anything)
            if (minute is null
                || minute.MinuteStart == default
                || string.IsNullOrWhiteSpace(minute.RiskLevel)
                || minute.RiskLevel.Length > MinuteSummary.RiskLevelMaxLength)
            {
                logger.LogWarning("Skipped invalid minute {MinuteStart}.", minute?.MinuteStart);
                continue;
            }

            valid.Add(minute);
        }

        // the same minute twice in one batch would be two inserts with the same key; the last one wins
        valid = valid
            .GroupBy(m => m.MinuteStart.ToUniversalTime())
            .Select(group => group.Last())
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

    // Items arrive as raw JSON and are deserialized one by one with the MVC options (string enums etc.):
    // an unknown enum name or a wrong type in one item skips only that item instead of a 400 for the batch.
    // Unreadable items become null and are then rejected by the validation below.
    private List<T?> ReadItems<T>(List<JsonElement>? items, string kind) where T : class
    {
        var read = new List<T?>();
        foreach (var item in items ?? [])
        {
            try
            {
                read.Add(item.Deserialize<T>(jsonOptions.Value.JsonSerializerOptions));
            }
            catch (JsonException ex)
            {
                // the message contains the JSON path, not the values (health data must not end up in logs)
                logger.LogWarning("Skipped unreadable {Kind}: {Error}", kind, ex.Message);
            }
        }

        return read;
    }

    // same rules as the [Required]/[Range] attributes on the DTOs
    private static bool IsValid([NotNullWhen(true)] object? dto) =>
        dto is not null
        && Validator.TryValidateObject(dto, new ValidationContext(dto), null, validateAllProperties: true)
        && dto switch
        {
            CreateRiskAlertDto alert => alert.Id != Guid.Empty,
            CreateFallAlertDto fall => fall.Id != Guid.Empty,
            _ => true,
        };
}
