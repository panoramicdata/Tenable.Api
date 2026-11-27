using System.Text.Json.Serialization;

namespace Tenable.Api.ExposureManagement.Models;

/// <summary>The Cyber Exposure Score of one exposure class.</summary>
public sealed class ExposureClassScore
{
	/// <summary>The exposure class, such as <c>VM</c> or <c>IDENTITY</c> (<c>exposure_class</c>).</summary>
	[JsonPropertyName("exposure_class")]
	public string? ExposureClass { get; init; }

	/// <summary>The score and grade (<c>ces_score</c>).</summary>
	[JsonPropertyName("ces_score")]
	public CesScore? CesScore { get; init; }
}
