using System.Text.Json.Serialization;

namespace Tenable.Api.ExposureManagement.Models;

/// <summary>A Cyber Exposure Score (CES) and its grade.</summary>
public sealed class CesScore
{
	/// <summary>The score, from 0 to 1000 (<c>score</c>).</summary>
	[JsonPropertyName("score")]
	public int? Score { get; init; }

	/// <summary>The grade: <c>A</c> to <c>F</c>, or <c>None</c> (<c>grade</c>).</summary>
	[JsonPropertyName("grade")]
	public string? Grade { get; init; }
}
