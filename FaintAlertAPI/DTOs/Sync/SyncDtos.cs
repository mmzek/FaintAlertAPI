using FaintAlertAPI.DTOs.FallAlert;
using FaintAlertAPI.DTOs.RiskAlert;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace FaintAlertAPI.DTOs.Sync;

public sealed record MinuteSummaryDto(DateTimeOffset MinuteStart, int? HrMedian, double? Rmssd, string RiskLevel);

/// <summary>
/// A batch the phone received from the watch and forwards as is.
/// Items are validated one by one in SyncService: one bad item must not block the whole batch,
/// because the phone confirms the batch to the watch only after this request succeeds.
/// </summary>
public sealed class SyncRequestDto
{
    [ValidateNever]
    public List<MinuteSummaryDto> Minutes { get; set; } = [];

    [ValidateNever]
    public List<CreateRiskAlertDto> RiskAlerts { get; set; } = [];

    // RiskAlertIds are ignored here: the server links a fall to the alerts that preceded it
    [ValidateNever]
    public List<CreateFallAlertDto> FallAlerts { get; set; } = [];
}

public sealed record HistoryDto(
    IReadOnlyCollection<MinuteSummaryDto> Minutes,
    IReadOnlyCollection<RiskAlertDto> RiskAlerts,
    IReadOnlyCollection<FallAlertDto> FallAlerts);
