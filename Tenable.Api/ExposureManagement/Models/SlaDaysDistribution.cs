using System.Text.Json.Serialization;

namespace Tenable.Api.ExposureManagement.Models;

/// <summary>The risks inside and outside the SLA, in days.</summary>
public sealed class SlaDaysDistribution
{
	/// <summary>Inside the SLA (<c>inside_sla</c>).</summary>
	[JsonPropertyName("inside_sla")]
	public int? InsideSla { get; init; }

	/// <summary>Outside the SLA (<c>outside_sla</c>).</summary>
	[JsonPropertyName("outside_sla")]
	public int? OutsideSla { get; init; }
}
