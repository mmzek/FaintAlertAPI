using FaintAlertAPI.Data;
using FaintAlertAPI.DTOs.FallAlert;
using FaintAlertAPI.Results;
using Microsoft.EntityFrameworkCore;

namespace FaintAlertAPI.Services;

/// <summary>
/// Stores fall alerts and links them to risk alerts of the same user.
/// </summary>
public sealed class FallAlertsService(FaintAlertDbContext context)
{
    public async Task<Result<FallAlertDto>> CreateAsync(Guid userId, CreateFallAlertDto dto, CancellationToken ct)
    {
        var riskAlertIds = dto.RiskAlertIds.Distinct().ToArray();
        var alerts = await context.RiskAlerts
            .Where(item => item.UserId == userId && riskAlertIds.Contains(item.Id))
            .ToListAsync(ct);

        if (alerts.Count != riskAlertIds.Length)
        {
            return Result<FallAlertDto>.Failure(
                Error.BadRequest("One or more risk alerts do not exist or do not belong to the current user."));
        }

        if (alerts.Any(alert => alert.FallAlertId is not null))
        {
            return Result<FallAlertDto>.Failure(
                Error.Conflict("One or more risk alerts are already linked to another fall alert."));
        }

        var fallAlert = new FallAlert
        {
            UserId = userId,
            OccurredAt = dto.OccurredAt!.Value.ToUniversalTime(),
            IsCancelledByUser = dto.IsCancelledByUser,
            ContactNotifiedAt = dto.ContactNotifiedAt?.ToUniversalTime(),
            RiskAlerts = alerts
        };

        // single SaveChanges is already atomic, no explicit transaction needed
        context.FallAlerts.Add(fallAlert);
        await context.SaveChangesAsync(ct);

        return Result<FallAlertDto>.Success(ToDto(fallAlert, riskAlertIds));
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

    private static FallAlertDto ToDto(FallAlert fall, IReadOnlyCollection<Guid> riskAlertIds) => new(
        fall.Id,
        fall.OccurredAt,
        fall.IsCancelledByUser,
        fall.ContactNotifiedAt,
        riskAlertIds);
}
