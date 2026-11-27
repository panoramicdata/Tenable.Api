using System.Text.Json.Serialization;

namespace Tenable.Api.ExposureManagement.Models;

/// <summary>The risks inside and outside the SLA.</summary>
public sealed class SlaRiskDistribution
{
	/// <summary>The risks inside the SLA (<c>risks_inside_sla</c>).</summary>
	[JsonPropertyName("risks_inside_sla")]
	public SlaRiskGroup? RisksInsideSla { get; init; }

	/// <summary>The risks outside the SLA (<c>risks_outside_sla</c>).</summary>
	[JsonPropertyName("risks_outside_sla")]
	public SlaRiskGroup? RisksOutsideSla { get; init; }
}
