using System.Text.Json.Serialization;

namespace Tenable.Api.ExposureManagement.Models;

/// <summary>The Cyber Exposure Scores of an exposure view card.</summary>
public sealed class ExposureCardScores
{
	/// <summary>The score of each exposure class (<c>per_exposure</c>).</summary>
	[JsonPropertyName("per_exposure")]
	public IReadOnlyList<ExposureClassScore> PerExposure { get; init; } = [];

	/// <summary>The score of each tag (<c>per_tag</c>).</summary>
	[JsonPropertyName("per_tag")]
	public IReadOnlyList<ExposureTagScore> PerTag { get; init; } = [];

	/// <summary>The total score (<c>total</c>).</summary>
	[JsonPropertyName("total")]
	public CesScore? Total { get; init; }
}
