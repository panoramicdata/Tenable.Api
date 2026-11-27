using System.Text.Json.Serialization;

namespace Tenable.Api.ExposureManagement.Models;

/// <summary>The business context of a group of SLA risks.</summary>
public sealed class SlaBusinessContext
{
	/// <summary>The tags that affect the group most (<c>top_affecting_tags</c>).</summary>
	[JsonPropertyName("top_affecting_tags")]
	public IReadOnlyList<ExposureCardTag> TopAffectingTags { get; init; } = [];

	/// <summary>What each data category contributes (<c>category_distribution</c>).</summary>
	[JsonPropertyName("category_distribution")]
	public IReadOnlyList<DataCategoryContribution> CategoryDistribution { get; init; } = [];

	/// <summary>What each exposure class contributes (<c>exposure_class_distribution</c>).</summary>
	[JsonPropertyName("exposure_class_distribution")]
	public IReadOnlyList<ExposureClassContribution> ExposureClassDistribution { get; init; } = [];
}
