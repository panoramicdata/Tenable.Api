using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Queries;

/// <summary>The paging state of a Platform list read with offset and limit (networks, connectors, tags).</summary>
public sealed class ListPagination
{
	/// <summary>How many items match (<c>total</c>).</summary>
	[JsonPropertyName("total")]
	public int? Total { get; init; }

	/// <summary>The page size (<c>limit</c>).</summary>
	[JsonPropertyName("limit")]
	public int? Limit { get; init; }

	/// <summary>How many items were skipped (<c>offset</c>).</summary>
	[JsonPropertyName("offset")]
	public int? Offset { get; init; }

	/// <summary>The sort applied (<c>sort</c>).</summary>
	[JsonPropertyName("sort")]
	public IReadOnlyList<ListSort> Sort { get; init; } = [];
}
