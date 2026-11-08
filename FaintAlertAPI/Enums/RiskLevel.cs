namespace FaintAlertAPI.Enums
{
    // the app sends only these two levels; values are explicit and stored as int,
    // so they must not change (0 is intentionally unused, former Low)
    public enum RiskLevel
    {
        Elevated = 1,
        High = 2
    }

    public enum UserResponse
    {
        Unknown = 0,
        Confirmed = 1,
        Dismissed = 2
    }
}
