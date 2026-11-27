using System.Text.Json.Serialization;

namespace Tenable.Api.ExposureManagement.Models;

/// <summary>What one exposure class contributes.</summary>
public sealed class ExposureClassContribution
{
	/// <summary>The exposure class (<c>exposure_class</c>).</summary>
	[JsonPropertyName("exposure_class")]
	public string? ExposureClass { get; init; }

	/// <summary>The contribution, as a percentage (<c>contribution_percentage</c>).</summary>
	[JsonPropertyName("contribution_percentage")]
	public double? ContributionPercentage { get; init; }
}
