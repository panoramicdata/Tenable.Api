using System.Text.Json.Serialization;

namespace Tenable.Api.ExposureManagement.Models;

/// <summary>The number of weaknesses at each severity.</summary>
public sealed class WeaknessSeverityCounts
{
	/// <summary>Low (<c>low</c>).</summary>
	[JsonPropertyName("low")]
	public int? Low { get; init; }

	/// <summary>Medium (<c>medium</c>).</summary>
	[JsonPropertyName("medium")]
	public int? Medium { get; init; }

	/// <summary>High (<c>high</c>).</summary>
	[JsonPropertyName("high")]
	public int? High { get; init; }

	/// <summary>Critical (<c>critical</c>).</summary>
	[JsonPropertyName("critical")]
	public int? Critical { get; init; }

	/// <summary>Every severity (<c>total</c>).</summary>
	[JsonPropertyName("total")]
	public int? Total { get; init; }
}
