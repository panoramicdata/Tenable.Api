using System.Text.Json.Serialization;

namespace Tenable.Api.ExposureManagement.Models;

/// <summary>The Cyber Exposure Score benchmark of an industry.</summary>
public sealed class IndustryBenchmark
{
	/// <summary>The ID of the industry (<c>industry_id</c>).</summary>
	[JsonPropertyName("industry_id")]
	public int? IndustryId { get; init; }

	/// <summary>The industry's score and grade (<c>ces_score</c>).</summary>
	[JsonPropertyName("ces_score")]
	public CesScore? CesScore { get; init; }
}
