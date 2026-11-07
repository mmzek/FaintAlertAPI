using FaintAlertAPI.Enums;
using System.ComponentModel.DataAnnotations;

namespace FaintAlertAPI.DTOs.RiskAlert;

public sealed class CreateRiskAlertDto
{
    [Required]
    [EnumDataType(typeof(RiskLevel))]
    public RiskLevel? RiskLevel { get; set; }

    [Range(0, 1000)]
    public double Rmssd { get; set; }

    [Range(20, 250)]
    public int HeartRate { get; set; }

    [Required]
    public DateTimeOffset? OccurredAt { get; set; }
}
