using System.Text.Json.Serialization;

namespace Tenable.Api.Models;

/// <summary>
/// A number for each of the low, medium, high and critical severity levels, keyed by their lower-case names: a count or a
/// percentage, as the deriving type says.
/// </summary>
public abstract class SeverityLevelsBase
{
	/// <summary>Low severity (<c>low</c>).</summary>
	[JsonPropertyName("low")]
	public int? Low { get; init; }

	/// <summary>Medium severity (<c>medium</c>).</summary>
	[JsonPropertyName("medium")]
	public int? Medium { get; init; }

	/// <summary>High severity (<c>high</c>).</summary>
	[JsonPropertyName("high")]
	public int? High { get; init; }

	/// <summary>Critical severity (<c>critical</c>).</summary>
	[JsonPropertyName("critical")]
	public int? Critical { get; init; }
}
