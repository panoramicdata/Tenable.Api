using System.Text.Json.Serialization;

namespace Tenable.Api.ExposureManagement.Models;

/// <summary>The Cyber Exposure Score and grade on one date.</summary>
public sealed class CesGradeTrendPoint
{
	/// <summary>The date (<c>date</c>).</summary>
	[JsonPropertyName("date")]
	public DateTimeOffset? Date { get; init; }

	/// <summary>The score and grade (<c>ces_score</c>).</summary>
	[JsonPropertyName("ces_score")]
	public CesScore? CesScore { get; init; }
}
