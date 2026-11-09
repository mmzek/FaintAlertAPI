using FaintAlertAPI.Data;
using FaintAlertAPI.DTOs.RiskAlert;
using FaintAlertAPI.Results;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace FaintAlertAPI.Services;

/// <summary>
/// Stores and queries risk alerts. Every method filters by userId so a user never sees other users' data.
/// </summary>
public sealed class RiskAlertsService(FaintAlertDbContext context)
{
    private static readonly Error NotFound = Error.NotFound("Risk alert not found.");
    private static readonly Error IdTaken = Error.Conflict("A risk alert with this id already exists.");

    /// <summary>
    /// Idempotent create: the same id sent again by the same user returns the stored alert (IsNew = false);
    /// an id that belongs to another user is a conflict.
    /// </summary>
    public async Task<Result<CreateOutcome<RiskAlertDto>>> CreateAsync(
        Guid userId, CreateRiskAlertDto dto, CancellationToken ct)
    {
        var id = dto.Id!.Value;
        if (id == Guid.Empty)
        {
            return Result<CreateOutcome<RiskAlertDto>>.Failure(Error.BadRequest("Id must not be an empty GUID."));
        }

        var existing = await FindExistingAsync(userId, id, ct);
        if (existing is not null)
        {
            return existing.Value;
        }

        var alert = new RiskAlert
        {
            Id = id,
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
        try
        {
            await context.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            // a concurrent retry inserted the same id between the check and the insert
            context.ChangeTracker.Clear();
            var raced = await FindExistingAsync(userId, id, ct);
            if (raced is null)
            {
                throw;
            }
            return raced.Value;
        }

        return Result<CreateOutcome<RiskAlertDto>>.Success(new CreateOutcome<RiskAlertDto>(ToDto(alert), IsNew: true));
    }

    // null = id is free; otherwise the replay result (same user) or a conflict (other user)
    private async Task<Result<CreateOutcome<RiskAlertDto>>?> FindExistingAsync(Guid userId, Guid id, CancellationToken ct)
    {
        var existing = await context.RiskAlerts
            .AsNoTracking()
            .SingleOrDefaultAsync(item => item.Id == id, ct);

        if (existing is null)
        {
            return null;
        }

        return existing.UserId == userId
            ? Result<CreateOutcome<RiskAlertDto>>.Success(new CreateOutcome<RiskAlertDto>(ToDto(existing), IsNew: false))
            : Result<CreateOutcome<RiskAlertDto>>.Failure(IdTaken);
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
