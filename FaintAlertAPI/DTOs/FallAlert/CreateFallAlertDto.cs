using System.ComponentModel.DataAnnotations;

namespace FaintAlertAPI.DTOs.FallAlert;

public sealed class CreateFallAlertDto
{
    // nullable + [Required] so a missing value returns 400 instead of silently becoming 0001-01-01
    [Required]
    public DateTimeOffset? OccurredAt { get; set; }
    public bool IsCancelledByUser { get; set; }
    public DateTimeOffset? ContactNotifiedAt { get; set; }
    public ICollection<Guid> RiskAlertIds { get; set; } = [];
}
