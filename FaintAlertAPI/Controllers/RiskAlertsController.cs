using FaintAlertAPI.DTOs.RiskAlert;
using FaintAlertAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FaintAlertAPI.Controllers;

/// <summary>
/// Faint risk alerts reported by the phone/watch. All queries are scoped to the current user.
/// </summary>
[Route("api/risk-alerts")]
[ApiController]
[Authorize]
public sealed class RiskAlertsController(RiskAlertsService service) : BaseController
{
    // history of the current user, newest first; both bounds are optional and inclusive
    [HttpGet]
    public async Task<ActionResult<IReadOnlyCollection<RiskAlertDto>>> Get(
        [FromQuery] DateTimeOffset? from, [FromQuery] DateTimeOffset? to, CancellationToken ct)
    {
        if (from > to)
        {
            return Problem(
                detail: "Parameter 'from' cannot be later than 'to'.",
                statusCode: StatusCodes.Status400BadRequest);
        }

        return Ok(await service.GetHistoryAsync(CurrentUserId, from, to, ct));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<RiskAlertDto>> GetById(Guid id, CancellationToken ct) =>
        ToActionResult(await service.GetByIdAsync(CurrentUserId, id, ct));

    [HttpPost]
    public async Task<ActionResult<RiskAlertDto>> Post(CreateRiskAlertDto dto, CancellationToken ct)
    {
        var result = await service.CreateAsync(CurrentUserId, dto, ct);
        if (!result.IsSuccess)
        {
            return MapErrorToResponse(result.Error);
        }

        var (alert, isNew) = result.Value;
        // 200 for a replayed upload (offline queue retry), 201 only when the alert was actually created
        return isNew ? CreatedAtAction(nameof(GetById), new { id = alert.Id }, alert) : Ok(alert);
    }

    // the user confirms or dismisses the alert on the phone
    [HttpPatch("{id:guid}")]
    public async Task<ActionResult<RiskAlertDto>> Patch(Guid id, UpdateRiskAlertDto dto, CancellationToken ct) =>
        ToActionResult(await service.UpdateAsync(CurrentUserId, id, dto, ct));
}
