namespace FaintAlertAPI.Enums;

// why the phone raised a risk alert; stored as int, values must not change
public enum RiskTrigger
{
    HrElevation = 0,
    HrDrop = 1,
    RmssdRise = 2
}
