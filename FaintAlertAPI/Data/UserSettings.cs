namespace FaintAlertAPI.Data;

/// <summary>
/// Per-user detection settings (one row per user).
/// </summary>
public class UserSettings
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public int? StandstillMinutes { get; set; }
    public TimeOnly DoNotDisturbStartTime { get; set; }
    public TimeOnly DoNotDisturbEndTime { get; set; }
    public bool IsFallDetectionEnabled { get; set; } = true;
    public bool IsNotifyContactOnFallEnabled { get; set; } = true;
    public User User { get; set; } = null!;
}
