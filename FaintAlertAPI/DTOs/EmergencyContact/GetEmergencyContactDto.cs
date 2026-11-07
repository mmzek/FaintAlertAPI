namespace FaintAlertAPI.DTOs.EmergencyContact;

public sealed record GetEmergencyContactDto(
    Guid Id,
    string Name,
    string Email,
    string Phone);
