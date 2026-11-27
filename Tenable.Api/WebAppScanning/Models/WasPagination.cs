using System.Text.Json.Serialization;

namespace Tenable.Api.WebAppScanning.Models;

/// <summary>The paging of a Web App Scanning list (<c>pagination</c>).</summary>
public sealed class WasPagination
{
	/// <summary>The total number of matching records (<c>total</c>).</summary>
	[JsonPropertyName("total")]
	public int? Total { get; init; }

	/// <summary>The number of records requested (<c>limit</c>).</summary>
	[JsonPropertyName("limit")]
	public int? Limit { get; init; }

	/// <summary>The first record returned (<c>offset</c>).</summary>
	[JsonPropertyName("offset")]
	public int? Offset { get; init; }

	/// <summary>How the results are sorted (<c>sort</c>).</summary>
	[JsonPropertyName("sort")]
	public IReadOnlyList<WasSort> Sort { get; init; } = [];
}
