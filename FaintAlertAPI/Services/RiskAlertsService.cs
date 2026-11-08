using FaintAlertAPI.Data;
using FaintAlertAPI.DTOs.RiskAlert;
using FaintAlertAPI.Results;
using Microsoft.EntityFrameworkCore;

namespace FaintAlertAPI.Services;

/// <summary>
/// Stores and queries risk alerts. Every method filters by userId so a user never sees other users' data.
/// </summary>
public sealed class RiskAlertsService(FaintAlertDbContext context)
{
    private static readonly Error NotFound = Error.NotFound("Risk alert not found.");

    public async Task<Result<RiskAlertDto>> CreateAsync(Guid userId, CreateRiskAlertDto dto, CancellationToken ct)
    {
        var alert = new RiskAlert
        {
            UserId = userId,
            RiskLevel = dto.RiskLevel!.Value,
            Trigger = dto.Trigger!.Value,
            HeartRate = dto.HeartRate,
            BaselineHr = dto.BaselineHr!.Value,
            PeakHr = dto.PeakHr,
            Rmssd = dto.Rmssd,
            // Npgsql only accepts offset 0 for timestamptz; the phone sends local time (+01:00)
            OccurredAt = dto.OccurredAt!.Value.ToUniversalTime()
        };

        context.RiskAlerts.Add(alert);
        await context.SaveChangesAsync(ct);
        return Result<RiskAlertDto>.Success(ToDto(alert));
    }

    public async Task<Result<RiskAlertDto>> GetByIdAsync(Guid userId, Guid id, CancellationToken ct)
    {
        var alert = await context.RiskAlerts
            .AsNoTracking()
            .SingleOrDefaultAsync(item => item.Id == id && item.UserId == userId, ct);

        return alert is null
            ? Result<RiskAlertDto>.Failure(NotFound)
            : Result<RiskAlertDto>.Success(ToDto(alert));
    }

    public async Task<Result<RiskAlertDto>> UpdateAsync(Guid userId, Guid id, UpdateRiskAlertDto dto, CancellationToken ct)
    {
        var alert = await context.RiskAlerts
            .SingleOrDefaultAsync(item => item.Id == id && item.UserId == userId, ct);
        if (alert is null)
        {
            return Result<RiskAlertDto>.Failure(NotFound);
        }

        alert.UserResponse = dto.UserResponse!.Value;
        await context.SaveChangesAsync(ct);
        return Result<RiskAlertDto>.Success(ToDto(alert));
    }

    public async Task<IReadOnlyCollection<RiskAlertDto>> GetHistoryAsync(
        Guid userId, DateTimeOffset? from, DateTimeOffset? to, CancellationToken ct)
    {
        var query = context.RiskAlerts
            .AsNoTracking()
            .Where(item => item.UserId == userId);

        if (from.HasValue)
        {
            var fromUtc = from.Value.ToUniversalTime();
            query = query.Where(item => item.OccurredAt >= fromUtc);
        }

        if (to.HasValue)
        {
            var toUtc = to.Value.ToUniversalTime();
            query = query.Where(item => item.OccurredAt <= toUtc);
        }

        return await query
            .OrderByDescending(item => item.OccurredAt)
            .Select(item => new RiskAlertDto(
                item.Id,
                item.RiskLevel,
                item.Trigger,
                item.HeartRate,
                item.BaselineHr,
                item.PeakHr,
                item.Rmssd,
                item.OccurredAt,
                item.UserResponse,
                item.FallAlertId))
            .ToListAsync(ct);
    }

    private static RiskAlertDto ToDto(RiskAlert alert) => new(
        alert.Id,
        alert.RiskLevel,
        alert.Trigger,
        alert.HeartRate,
        alert.BaselineHr,
        alert.PeakHr,
        alert.Rmssd,
        alert.OccurredAt,
        alert.UserResponse,
        alert.FallAlertId);
}
