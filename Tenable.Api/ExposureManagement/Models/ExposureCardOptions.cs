using Refit;

namespace Tenable.Api.ExposureManagement.Models;

/// <summary>Optional query parameters of <c>GET api/v1/t1/exposure-view/cards/{card_id}</c>.</summary>
public sealed class ExposureCardOptions
{
	/// <summary>The start of the trend data; the default range is the last 30 days (<c>trend_start_date</c>).</summary>
	[AliasAs("trend_start_date")]
	public DateTimeOffset? TrendStartDate { get; init; }

	/// <summary>The end of the trend data (<c>trend_end_date</c>).</summary>
	[AliasAs("trend_end_date")]
	public DateTimeOffset? TrendEndDate { get; init; }

	/// <summary>The start of the SLA efficiency data (<c>sla_efficiency_start_date</c>).</summary>
	[AliasAs("sla_efficiency_start_date")]
	public DateTimeOffset? SlaEfficiencyStartDate { get; init; }

	/// <summary>The end of the SLA efficiency data (<c>sla_efficiency_end_date</c>).</summary>
	[AliasAs("sla_efficiency_end_date")]
	public DateTimeOffset? SlaEfficiencyEndDate { get; init; }

	/// <summary><c>ANY</c> (Tenable's default), <c>REMEDIATED</c> or <c>NON_REMEDIATED</c> (<c>sla_breakdown_filter</c>).</summary>
	[AliasAs("sla_breakdown_filter")]
	public string? SlaBreakdownFilter { get; init; }

	/// <summary>Whether to include trend events (<c>include_trend_events</c>).</summary>
	[AliasAs("include_trend_events")]
	public bool? IncludeTrendEvents { get; init; }
}
