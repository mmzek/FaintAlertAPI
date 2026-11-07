using FaintAlertAPI.Data;
using FaintAlertAPI.DTOs.Account;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace FaintAlertAPI.Controllers;

/// <summary>
/// Account endpoints that Identity API endpoints do not cover: registration with DisplayName and account deletion.
/// </summary>
[Route("api/account")]
[ApiController]
public sealed class AccountController(UserManager<User> userManager) : BaseController
{
    // replaces Identity's /api/auth/register, which cannot accept DisplayName
    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<IActionResult> Register(RegisterDto dto)
    {
        var email = dto.Email.Trim();
        var user = new User
        {
            UserName = email,
            Email = email,
            DisplayName = dto.DisplayName.Trim()
        };

        var result = await userManager.CreateAsync(user, dto.Password);
        return result.Succeeded ? Ok() : IdentityErrors(result);
    }

    // GDPR art. 17: removes the user and, via cascade, emergency contact, settings and all alerts
    [HttpDelete]
    [Authorize]
    public async Task<IActionResult> Delete([FromBody] DeleteAccountDto dto)
    {
        var user = await userManager.GetUserAsync(User);
        if (user is null)
        {
            return Unauthorized();
        }

        if (!await userManager.CheckPasswordAsync(user, dto.Password))
        {
            return Problem(detail: "Invalid password.", statusCode: StatusCodes.Status400BadRequest);
        }

        var result = await userManager.DeleteAsync(user);
        return result.Succeeded ? NoContent() : IdentityErrors(result);
    }

    private ActionResult IdentityErrors(IdentityResult result)
    {
        foreach (var error in result.Errors)
        {
            ModelState.AddModelError(error.Code, error.Description);
        }
        return ValidationProblem(ModelState);
    }
}
