using System.Text.Json.Serialization;

namespace Tenable.Api.ExposureManagement.Models;

/// <summary>How the risks of an exposure class divide inside and outside the SLA.</summary>
public sealed class SlaBreakdown
{
	/// <summary>The risks inside and outside the SLA (<c>risk_distribution</c>).</summary>
	[JsonPropertyName("risk_distribution")]
	public SlaRiskDistribution? RiskDistribution { get; init; }

	/// <summary>The risks inside and outside the SLA, in days (<c>risk_distribution_in_days</c>).</summary>
	[JsonPropertyName("risk_distribution_in_days")]
	public SlaDaysDistribution? RiskDistributionInDays { get; init; }

	/// <summary>What each exposure class contributes (<c>exposure_category_breakdown</c>).</summary>
	[JsonPropertyName("exposure_category_breakdown")]
	public IReadOnlyList<ExposureClassContribution> ExposureCategoryBreakdown { get; init; } = [];

	/// <summary>The tags that affect the SLA most (<c>top_affecting_tags</c>).</summary>
	[JsonPropertyName("top_affecting_tags")]
	public IReadOnlyList<ExposureCardTag> TopAffectingTags { get; init; } = [];
}
