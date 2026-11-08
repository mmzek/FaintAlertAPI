using FaintAlertAPI.Enums;

namespace FaintAlertAPI.DTOs.RiskAlert;

public sealed record RiskAlertDto(
    Guid Id,
    RiskLevel RiskLevel,
    RiskTrigger Trigger,
    int HeartRate,
    double BaselineHr,
    double? PeakHr,
    double? Rmssd,
    DateTimeOffset OccurredAt,
    UserResponse? UserResponse,
    Guid? FallAlertId);
