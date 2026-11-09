using FaintAlertAPI.DTOs.FallAlert;
using FaintAlertAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FaintAlertAPI.Controllers;

/// <summary>
/// Detected falls, optionally linked to the risk alerts that preceded them.
/// </summary>
[Route("api/fall-alerts")]
[ApiController]
[Authorize]
public sealed class FallAlertsController(FallAlertsService service) : BaseController
{
    // history of the current user, newest first; both bounds are optional and inclusive
    [HttpGet]
    public async Task<ActionResult<IReadOnlyCollection<FallAlertDto>>> Get(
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
    public async Task<ActionResult<FallAlertDto>> GetById(Guid id, CancellationToken ct) =>
        ToActionResult(await service.GetByIdAsync(CurrentUserId, id, ct));

    [HttpPost]
    public async Task<ActionResult<FallAlertDto>> Post(CreateFallAlertDto dto, CancellationToken ct)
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
}
