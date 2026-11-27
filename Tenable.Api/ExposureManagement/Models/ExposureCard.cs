using System.Text.Json.Serialization;

namespace Tenable.Api.ExposureManagement.Models;

/// <summary>An exposure view card with its scores, trends and SLA details.</summary>
public sealed class ExposureCard : ExposureCardBase
{
	/// <summary>The Cyber Exposure Scores per exposure class, per tag, and in total (<c>ces_scores</c>).</summary>
	[JsonPropertyName("ces_scores")]
	public ExposureCardScores? CesScores { get; init; }

	/// <summary>The exposure classes of the card (<c>exposures</c>).</summary>
	[JsonPropertyName("exposures")]
	public IReadOnlyList<string> Exposures { get; init; } = [];

	/// <summary>The metrics of each exposure class, by class (<c>exposure_classes_details</c>).</summary>
	[JsonPropertyName("exposure_classes_details")]
	public IReadOnlyDictionary<string, ExposureClassDetails> ExposureClassesDetails { get; init; } = new Dictionary<string, ExposureClassDetails>();
}
