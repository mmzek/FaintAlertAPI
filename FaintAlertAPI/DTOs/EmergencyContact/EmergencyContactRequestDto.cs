using System.ComponentModel.DataAnnotations;

namespace FaintAlertAPI.DTOs.EmergencyContact;

public sealed class EmergencyContactRequestDto
{
    [Required]
    [MaxLength(Data.EmergencyContact.NameMaxLength)]
    public required string Name { get; set; }

    [Required]
    [EmailAddress]
    [MaxLength(Data.EmergencyContact.EmailMaxLength)]
    public required string Email { get; set; }

    [Required]
    [Phone]
    [MaxLength(Data.EmergencyContact.PhoneMaxLength)]
    public required string Phone { get; set; }
}
