using FaintAlertAPI.Data;
using FaintAlertAPI.DTOs.FallAlert;
using FaintAlertAPI.Results;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace FaintAlertAPI.Services;

/// <summary>
/// Stores fall alerts and links them to risk alerts of the same user.
/// </summary>
public sealed class FallAlertsService(FaintAlertDbContext context)
{
    private static readonly Error IdTaken = Error.Conflict("A fall alert with this id already exists.");

    /// <summary>
    /// Idempotent create: the same id sent again by the same user returns the stored fall alert (IsNew = false);
    /// an id that belongs to another user is a conflict.
    /// </summary>
    public async Task<Result<CreateOutcome<FallAlertDto>>> CreateAsync(
        Guid userId, CreateFallAlertDto dto, CancellationToken ct)
    {
        var id = dto.Id!.Value;
        if (id == Guid.Empty)
        {
            return Result<CreateOutcome<FallAlertDto>>.Failure(Error.BadRequest("Id must not be an empty GUID."));
        }

        // checked before the risk alert validation: on a replay those alerts are already linked to this fall
        var existing = await FindExistingAsync(userId, id, ct);
        if (existing is not null)
        {
            return existing.Value;
        }

        var riskAlertIds = dto.RiskAlertIds.Distinct().ToArray();
        var alerts = await context.RiskAlerts
            .Where(item => item.UserId == userId && riskAlertIds.Contains(item.Id))
            .ToListAsync(ct);

        if (alerts.Count != riskAlertIds.Length)
        {
            return Result<CreateOutcome<FallAlertDto>>.Failure(
                Error.BadRequest("One or more risk alerts do not exist or do not belong to the current user."));
        }

        if (alerts.Any(alert => alert.FallAlertId is not null))
        {
            return Result<CreateOutcome<FallAlertDto>>.Failure(
                Error.Conflict("One or more risk alerts are already linked to another fall alert."));
        }

        var fallAlert = new FallAlert
        {
            Id = id,
            UserId = userId,
            OccurredAt = dto.OccurredAt!.Value.ToUniversalTime(),
            IsCancelledByUser = dto.IsCancelledByUser,
            ContactNotifiedAt = dto.ContactNotifiedAt?.ToUniversalTime(),
            RiskAlerts = alerts
        };

        // single SaveChanges is already atomic, no explicit transaction needed
        context.FallAlerts.Add(fallAlert);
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

        return Result<CreateOutcome<FallAlertDto>>.Success(
            new CreateOutcome<FallAlertDto>(ToDto(fallAlert, riskAlertIds), IsNew: true));
    }

    // null = id is free; otherwise the replay result (same user) or a conflict (other user)
    private async Task<Result<CreateOutcome<FallAlertDto>>?> FindExistingAsync(Guid userId, Guid id, CancellationToken ct)
    {
        var ownerId = await context.FallAlerts
            .Where(item => item.Id == id)
            .Select(item => (Guid?)item.UserId)
            .SingleOrDefaultAsync(ct);

        if (ownerId is null)
        {
            return null;
        }

        if (ownerId != userId)
        {
            return Result<CreateOutcome<FallAlertDto>>.Failure(IdTaken);
        }

        var stored = await GetByIdAsync(userId, id, ct);
        return stored.IsSuccess
            ? Result<CreateOutcome<FallAlertDto>>.Success(new CreateOutcome<FallAlertDto>(stored.Value, IsNew: false))
            : Result<CreateOutcome<FallAlertDto>>.Failure(stored.Error);
    }

    public async Task<Result<FallAlertDto>> GetByIdAsync(Guid userId, Guid id, CancellationToken ct)
    {
        var dto = await context.FallAlerts
            .AsNoTracking()
            .Where(item => item.Id == id && item.UserId == userId)
            .Select(item => new FallAlertDto(
                item.Id,
                item.OccurredAt,
                item.IsCancelledByUser,
                item.ContactNotifiedAt,
                item.RiskAlerts.Select(alert => alert.Id).ToList()))
            .SingleOrDefaultAsync(ct);

        return dto is null
            ? Result<FallAlertDto>.Failure(Error.NotFound("Fall alert not found."))
            : Result<FallAlertDto>.Success(dto);
    }

    public async Task<IReadOnlyCollection<FallAlertDto>> GetHistoryAsync(
        Guid userId, DateTimeOffset? from, DateTimeOffset? to, CancellationToken ct)
    {
        var query = context.FallAlerts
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
            .Select(item => new FallAlertDto(
                item.Id,
                item.OccurredAt,
                item.IsCancelledByUser,
                item.ContactNotifiedAt,
                item.RiskAlerts.Select(alert => alert.Id).ToList()))
            .ToListAsync(ct);
    }

    private static FallAlertDto ToDto(FallAlert fall, IReadOnlyCollection<Guid> riskAlertIds) => new(
        fall.Id,
        fall.OccurredAt,
        fall.IsCancelledByUser,
        fall.ContactNotifiedAt,
        riskAlertIds);
}
