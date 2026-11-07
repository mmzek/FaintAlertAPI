using FaintAlertAPI.Enums;

namespace FaintAlertAPI.DTOs.RiskAlert;

public sealed record RiskAlertDto(
    Guid Id,
    RiskLevel RiskLevel,
    double Rmssd,
    int HeartRate,
    DateTimeOffset OccurredAt,
    UserResponse? UserResponse,
    Guid? FallAlertId);
