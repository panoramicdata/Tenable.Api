using System.Text.Json.Serialization;

namespace Tenable.Api.ExposureManagement.Models;

/// <summary>One detail of a Cyber Exposure Score event.</summary>
public sealed class ScoreEventDetail
{
	/// <summary>How many points the event changed the score by (<c>affected_points</c>).</summary>
	[JsonPropertyName("affected_points")]
	public int? AffectedPoints { get; init; }

	/// <summary>The risk categories (<c>risk_categories</c>).</summary>
	[JsonPropertyName("risk_categories")]
	public IReadOnlyList<string> RiskCategories { get; init; } = [];

	/// <summary>The exposure classes (<c>exposure_classes</c>).</summary>
	[JsonPropertyName("exposure_classes")]
	public IReadOnlyList<string> ExposureClasses { get; init; } = [];

	/// <summary>The change (<c>description</c>).</summary>
	[JsonPropertyName("description")]
	public ScoreEventChange? Description { get; init; }
}
