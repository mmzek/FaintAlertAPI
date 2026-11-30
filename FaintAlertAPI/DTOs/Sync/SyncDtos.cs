using System.Text.Json;
using FaintAlertAPI.DTOs.FallAlert;
using FaintAlertAPI.DTOs.RiskAlert;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace FaintAlertAPI.DTOs.Sync;

public sealed record MinuteSummaryDto(DateTimeOffset MinuteStart, int? HrMedian, double? Rmssd, string RiskLevel);

/// <summary>
/// A batch the phone received from the watch and forwards as is.
/// Items are read and validated one by one in SyncService: one bad item must not block the whole batch,
/// because the phone confirms the batch to the watch only after this request succeeds.
/// Items are raw JSON on purpose: with typed lists a single unknown enum name or wrong type
/// would fail deserialization of the whole body (400) before any code runs.
/// Shapes: <see cref="MinuteSummaryDto"/>, <see cref="CreateRiskAlertDto"/>,
/// <see cref="CreateFallAlertDto"/> (its RiskAlertIds are ignored, the server links falls itself).
/// </summary>
public sealed class SyncRequestDto
{
    [ValidateNever]
    public List<JsonElement>? Minutes { get; set; }

    [ValidateNever]
    public List<JsonElement>? RiskAlerts { get; set; }

    [ValidateNever]
    public List<JsonElement>? FallAlerts { get; set; }
}

public sealed record HistoryDto(
    IReadOnlyCollection<MinuteSummaryDto> Minutes,
    IReadOnlyCollection<RiskAlertDto> RiskAlerts,
    IReadOnlyCollection<FallAlertDto> FallAlerts);
