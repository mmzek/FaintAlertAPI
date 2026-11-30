namespace FaintAlertAPI.Data;

/// <summary>
/// One minute of a measurement episode computed on the watch: median heart rate, RMSSD and the highest risk level.
/// The phone builds episodes and charts from these minutes.
/// </summary>
public class MinuteSummary
{
    public const int RiskLevelMaxLength = 16;

    public Guid UserId { get; set; }
    // start of the minute; together with UserId it is the primary key, so a resent minute overwrites the old one
    public DateTimeOffset MinuteStart { get; set; }
    public int? HrMedian { get; set; }
    public double? Rmssd { get; set; }
    // watch level name (IDLE, BASELINE, MONITORING, ELEVATED, WARNING, FALL)
    public string RiskLevel { get; set; } = string.Empty;
    public User User { get; set; } = null!;
}
