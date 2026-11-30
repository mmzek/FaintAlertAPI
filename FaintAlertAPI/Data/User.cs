using Microsoft.AspNetCore.Identity;

namespace FaintAlertAPI.Data;

public class User : IdentityUser<Guid>
{
    public const int DisplayNameMaxLength = 100;

    // not "required": Identity APIs need TUser : new(); enforced by RegisterDto + NOT NULL column
    public string DisplayName { get; set; } = string.Empty;
    public EmergencyContact? EmergencyContact { get; set; }
    public ICollection<RiskAlert> RiskAlerts { get; set; } = [];
    public ICollection<FallAlert> FallAlerts { get; set; } = [];
    public ICollection<MinuteSummary> MinuteSummaries { get; set; } = [];
    public UserSettings? Settings { get; set; }
}
