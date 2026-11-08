using FaintAlertAPI.Enums;
using System.ComponentModel.DataAnnotations;

namespace FaintAlertAPI.DTOs.RiskAlert;

public sealed class CreateRiskAlertDto
{
    [Required]
    [EnumDataType(typeof(RiskLevel))]
    public RiskLevel? RiskLevel { get; set; }

    [Required]
    [EnumDataType(typeof(RiskTrigger))]
    public RiskTrigger? Trigger { get; set; }

    [Range(20, 250)]
    public int HeartRate { get; set; }

    [Required]
    [Range(20, 250)]
    public double? BaselineHr { get; set; }

    [Range(20, 250)]
    public double? PeakHr { get; set; }

    // optional: RMSSD may not be computed yet when the alert is raised
    [Range(0, 1000)]
    public double? Rmssd { get; set; }

    [Required]
    public DateTimeOffset? OccurredAt { get; set; }
}
