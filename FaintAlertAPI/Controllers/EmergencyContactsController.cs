using FaintAlertAPI.DTOs.EmergencyContact;
using FaintAlertAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FaintAlertAPI.Controllers;

/// <summary>
/// The single emergency contact of the current user (notified by the phone after a fall).
/// </summary>
[Route("api/emergency-contact")]
[ApiController]
[Authorize]
public sealed class EmergencyContactsController(EmergencyContactService service) : BaseController
{
    [HttpGet]
    public async Task<ActionResult<GetEmergencyContactDto>> Get(CancellationToken ct) =>
        ToActionResult(await service.GetAsync(CurrentUserId, ct));

    // PUT creates the contact if missing, otherwise replaces it
    [HttpPut]
    public async Task<ActionResult<GetEmergencyContactDto>> Put(EmergencyContactRequestDto dto, CancellationToken ct) =>
        ToActionResult(await service.UpsertAsync(CurrentUserId, dto, ct));

    [HttpDelete]
    public async Task<IActionResult> Delete(CancellationToken ct) =>
        ToActionResult(await service.DeleteAsync(CurrentUserId, ct));
}
