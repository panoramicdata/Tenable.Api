using System.Text.Json.Serialization;

namespace Tenable.Api.ExposureManagement.Models;

/// <summary>An exposure view card, as listed.</summary>
public sealed class ExposureCardSummary : ExposureCardBase
{
	/// <summary>The Cyber Exposure Score and grade (<c>ces_score</c>).</summary>
	[JsonPropertyName("ces_score")]
	public CesScore? CesScore { get; init; }

	/// <summary>The overall SLA percentage (<c>sla_percentage</c>).</summary>
	[JsonPropertyName("sla_percentage")]
	public double? SlaPercentage { get; init; }

	/// <summary>The exposure classes of the card (<c>exposure_class</c>).</summary>
	[JsonPropertyName("exposure_class")]
	public IReadOnlyList<string> ExposureClasses { get; init; } = [];
}
