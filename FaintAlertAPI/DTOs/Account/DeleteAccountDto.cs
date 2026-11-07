using System.ComponentModel.DataAnnotations;

namespace FaintAlertAPI.DTOs.Account;

public sealed class DeleteAccountDto
{
    // re-authentication: a stolen access token alone must not be enough to wipe the account
    [Required]
    public required string Password { get; set; }
}
