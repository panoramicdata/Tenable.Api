using System.Text.Json.Serialization;

namespace Tenable.Api.ExposureManagement.Models;

/// <summary>The SLA efficiency at one severity.</summary>
public sealed class SlaEfficiency
{
	/// <summary>The severity, such as <c>CRITICAL</c> or <c>OVERALL</c> (<c>sla_severity_level</c>).</summary>
	[JsonPropertyName("sla_severity_level")]
	public string? SeverityLevel { get; init; }

	/// <summary>The number of risks inside the SLA (<c>sla_inside_count</c>).</summary>
	[JsonPropertyName("sla_inside_count")]
	public int? InsideCount { get; init; }

	/// <summary>The total number of risks (<c>sla_total_count</c>).</summary>
	[JsonPropertyName("sla_total_count")]
	public int? TotalCount { get; init; }

	/// <summary>The efficiency (<c>sla_efficiency</c>).</summary>
	[JsonPropertyName("sla_efficiency")]
	public double? Efficiency { get; init; }

	/// <summary>The target efficiency (<c>sla_efficiency_target</c>).</summary>
	[JsonPropertyName("sla_efficiency_target")]
	public double? EfficiencyTarget { get; init; }
}
