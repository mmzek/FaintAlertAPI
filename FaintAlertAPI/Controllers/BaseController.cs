using FaintAlertAPI.Results;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FaintAlertAPI.Controllers;

/// <summary>
/// Common base for API controllers: current user id and mapping of <see cref="Result"/> / <see cref="Error"/>
/// to HTTP responses (errors become RFC 7807 ProblemDetails).
/// </summary>
public abstract class BaseController : ControllerBase
{
    // [Authorize] guarantees the NameIdentifier claim (Identity stores the user id there)
    protected Guid CurrentUserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    protected ActionResult<T> ToActionResult<T>(Result<T> result) =>
        result.IsSuccess ? Ok(result.Value) : MapErrorToResponse(result.Error);

    protected ActionResult ToActionResult(Result result) =>
        result.IsSuccess ? NoContent() : MapErrorToResponse(result.Error);

    /// <summary>
    /// Maps a domain error code to a status code; unknown codes are treated as 500.
    /// </summary>
    protected ActionResult MapErrorToResponse(Error error)
    {
        if (error.IsNone)
        {
            return Problem();
        }

        var statusCode = error.Code switch
        {
            Error.NotFoundCode => StatusCodes.Status404NotFound,
            Error.BadRequestCode => StatusCodes.Status400BadRequest,
            Error.ConflictCode => StatusCodes.Status409Conflict,
            _ => StatusCodes.Status500InternalServerError
        };

        return Problem(detail: error.Message, title: error.Code, statusCode: statusCode);
    }
}
