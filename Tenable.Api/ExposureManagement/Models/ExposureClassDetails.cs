using System.Text.Json.Serialization;

namespace Tenable.Api.ExposureManagement.Models;

/// <summary>The metrics of one exposure class of an exposure view card.</summary>
public sealed class ExposureClassDetails
{
	/// <summary>How the score compares to the industry and to all customers (<c>score_benchmark</c>).</summary>
	[JsonPropertyName("score_benchmark")]
	public ScoreBenchmark? ScoreBenchmark { get; init; }

	/// <summary>The share of assets at each risk level (<c>asset_risk_breakdown</c>).</summary>
	[JsonPropertyName("asset_risk_breakdown")]
	public AssetRiskBreakdown? AssetRiskBreakdown { get; init; }

	/// <summary>The score over time, the target and the events that changed it (<c>score_trend_metric</c>).</summary>
	[JsonPropertyName("score_trend_metric")]
	public ScoreTrendMetric? ScoreTrendMetric { get; init; }

	/// <summary>The SLA efficiency at each severity (<c>sla_efficiency</c>).</summary>
	[JsonPropertyName("sla_efficiency")]
	public IReadOnlyList<SlaEfficiency> SlaEfficiency { get; init; } = [];

	/// <summary>How risks divide inside and outside the SLA (<c>sla_breakdown</c>).</summary>
	[JsonPropertyName("sla_breakdown")]
	public SlaBreakdown? SlaBreakdown { get; init; }
}
