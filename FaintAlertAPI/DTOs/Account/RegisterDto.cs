using System.ComponentModel.DataAnnotations;

namespace FaintAlertAPI.DTOs.Account;

public sealed class RegisterDto
{
    [Required]
    [EmailAddress]
    [MaxLength(256)]
    public required string Email { get; set; }

    // complexity rules are enforced by Identity's password validators
    [Required]
    public required string Password { get; set; }

    [Required]
    [MaxLength(Data.User.DisplayNameMaxLength)]
    public required string DisplayName { get; set; }
}
