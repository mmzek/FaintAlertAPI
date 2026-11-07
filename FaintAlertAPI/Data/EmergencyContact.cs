namespace FaintAlertAPI.Data;

/// <summary>
/// Person notified after a fall. Max lengths are shared with the request DTO validation.
/// </summary>
public class EmergencyContact
{
    public const int NameMaxLength = 50;
    public const int PhoneMaxLength = 20;
    public const int EmailMaxLength = 256;

    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public required string Name { get; set; }
    public required string Phone { get; set; }
    public required string Email { get; set; }
    public User User { get; set; } = null!;
}
