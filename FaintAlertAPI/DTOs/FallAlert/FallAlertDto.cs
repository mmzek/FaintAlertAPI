namespace FaintAlertAPI.DTOs.FallAlert;

public sealed record FallAlertDto(
    Guid Id,
    DateTimeOffset OccurredAt,
    bool IsCancelledByUser,
    DateTimeOffset? ContactNotifiedAt,
    IReadOnlyCollection<Guid> RiskAlertIds);
