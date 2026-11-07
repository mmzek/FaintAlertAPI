using FaintAlertAPI.Enums;
using System.ComponentModel.DataAnnotations;

namespace FaintAlertAPI.DTOs.RiskAlert;

public sealed class UpdateRiskAlertDto
{
    [Required]
    [EnumDataType(typeof(UserResponse))]
    public UserResponse? UserResponse { get; set; }
}
