using System.Text.Json.Serialization;

namespace Tenable.Api.Asm.Models;

/// <summary>Asset counts and aggregations of the current ASM inventory (<c>POST dashboard</c>).</summary>
public sealed class Dashboard
{
	/// <summary>Counts by asset kind (<c>stats</c>).</summary>
	[JsonPropertyName("stats")]
	public AssetStats? Stats { get; init; }

	/// <summary>One aggregation per requested column (<c>aggregations</c>).</summary>
	[JsonPropertyName("aggregations")]
	public IReadOnlyList<DashboardAggregation> Aggregations { get; init; } = [];
}
