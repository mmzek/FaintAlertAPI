using FaintAlertAPI.DTOs.Sync;
using FaintAlertAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FaintAlertAPI.Controllers;

/// <summary>
/// The phone is a gateway: it forwards batches from the watch here and reads the history for its screens.
/// </summary>
[ApiController]
[Authorize]
public sealed class SyncController(SyncService service) : BaseController
{
    // 204 = batch stored; only then the phone confirms the batch to the watch
    [HttpPost("api/sync")]
    public async Task<ActionResult> Post(SyncRequestDto dto, CancellationToken ct)
    {
        await service.SaveAsync(CurrentUserId, dto, ct);
        return NoContent();
    }

    // minutes, risk alerts and falls of the current user; both bounds are optional and inclusive
    [HttpGet("api/history")]
    public async Task<ActionResult<HistoryDto>> Get(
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
}
