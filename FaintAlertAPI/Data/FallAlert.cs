namespace FaintAlertAPI.Data;

/// <summary>
/// A detected fall. IsCancelledByUser = the user cancelled the countdown before the contact was notified.
/// </summary>
public class FallAlert
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public DateTimeOffset OccurredAt { get; set; }
    public bool IsCancelledByUser { get; set; }
    public DateTimeOffset? ContactNotifiedAt { get; set; }
    public User User { get; set; } = null!;
    // there might be a few risk alerts before a fall
    public ICollection<RiskAlert> RiskAlerts { get; set; } = [];
}
