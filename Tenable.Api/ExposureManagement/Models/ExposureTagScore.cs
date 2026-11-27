using System.Text.Json.Serialization;

namespace Tenable.Api.ExposureManagement.Models;

/// <summary>The Cyber Exposure Score of one tag.</summary>
public sealed class ExposureTagScore
{
	/// <summary>The tag (<c>tag</c>).</summary>
	[JsonPropertyName("tag")]
	public ExposureCardTag? Tag { get; init; }

	/// <summary>The score and grade (<c>ces_score</c>).</summary>
	[JsonPropertyName("ces_score")]
	public CesScore? CesScore { get; init; }
}
