using System.Text.Json.Serialization;

namespace Tenable.Api.Asm.Models;

/// <summary>The buckets of one ASM dashboard column.</summary>
public sealed class DashboardAggregation
{
	/// <summary>The asset property (<c>column</c>), such as <c>ipgeo.asn</c>.</summary>
	[JsonPropertyName("column")]
	public string? Column { get; init; }

	/// <summary>For a date column, the range each bucket covers (<c>interval</c>), such as <c>1d</c>.</summary>
	[JsonPropertyName("interval")]
	public string? Interval { get; init; }

	/// <summary>The buckets (<c>data</c>).</summary>
	[JsonPropertyName("data")]
	public IReadOnlyList<DashboardBucket> Buckets { get; init; } = [];
}
