using FaintAlertAPI.Enums;

namespace FaintAlertAPI.Data;

/// <summary>
/// A faint risk event detected by the watch (health data, see GDPR art. 9).
/// </summary>
public class RiskAlert
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public Guid? FallAlertId { get; set; }
    public RiskLevel RiskLevel { get; set; }
    public RiskTrigger Trigger { get; set; }
    // heart rate at the moment of the alert
    public int HeartRate { get; set; }
    // detection rules are relative, so HR alone is meaningless without the baseline
    public double BaselineHr { get; set; }
    // peak before the drop, needed to interpret HrDrop alerts
    public double? PeakHr { get; set; }
    // null when RMSSD was not computed yet; fully meaningful only for RmssdRise
    public double? Rmssd { get; set; }
    public UserResponse? UserResponse { get; set; }
    // OccurredAt comes from the device, not server time (upload can be delayed)
    public DateTimeOffset OccurredAt { get; set; }
    public User User { get; set; } = null!;
    public FallAlert? FallAlert { get; set; }
}
