using System.Text.Json.Serialization;

namespace Tenable.Api.ExposureManagement.Models;

/// <summary>What one data category contributes.</summary>
public sealed class DataCategoryContribution
{
	/// <summary>The data category (<c>data_category</c>).</summary>
	[JsonPropertyName("data_category")]
	public string? DataCategory { get; init; }

	/// <summary>The contribution, as a percentage (<c>contribution_percentage</c>).</summary>
	[JsonPropertyName("contribution_percentage")]
	public double? ContributionPercentage { get; init; }
}
