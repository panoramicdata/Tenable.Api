using System.Text.Json.Serialization;

namespace Tenable.Api.WebAppScanning.Models;

/// <summary>A range or set of scores to filter on; combine the comparisons that make sense together.</summary>
public sealed class WasScoreRange
{
	/// <summary>Scores equal to one of these (<c>eq</c>).</summary>
	[JsonPropertyName("eq")]
	public IReadOnlyList<double>? Eq { get; init; }

	/// <summary>Scores equal to none of these (<c>neq</c>).</summary>
	[JsonPropertyName("neq")]
	public IReadOnlyList<double>? Neq { get; init; }

	/// <summary>Scores greater than this (<c>gt</c>).</summary>
	[JsonPropertyName("gt")]
	public double? Gt { get; init; }

	/// <summary>Scores greater than or equal to this (<c>gte</c>).</summary>
	[JsonPropertyName("gte")]
	public double? Gte { get; init; }

	/// <summary>Scores less than this (<c>lt</c>).</summary>
	[JsonPropertyName("lt")]
	public double? Lt { get; init; }

	/// <summary>Scores less than or equal to this (<c>lte</c>).</summary>
	[JsonPropertyName("lte")]
	public double? Lte { get; init; }
}
