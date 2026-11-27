using System.Text.Json.Serialization;

namespace Tenable.Api.ExposureManagement.Models;

/// <summary>The Cyber Exposure Score on one date.</summary>
public sealed class CesTrendPoint
{
	/// <summary>The date (<c>date</c>).</summary>
	[JsonPropertyName("date")]
	public DateTimeOffset? Date { get; init; }

	/// <summary>The score, from 0 to 1000 (<c>ces_score</c>).</summary>
	[JsonPropertyName("ces_score")]
	public int? CesScore { get; init; }
}
