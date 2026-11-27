using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Paging;

/// <summary>The paging details of one page of a Platform list (<c>pagination</c>).</summary>
public sealed class ListPagination
{
	/// <summary>How many records match in all (<c>total</c>).</summary>
	[JsonPropertyName("total")]
	public int? Total { get; init; }

	/// <summary>How many records were requested (<c>limit</c>).</summary>
	[JsonPropertyName("limit")]
	public int? Limit { get; init; }

	/// <summary>How many records were skipped (<c>offset</c>).</summary>
	[JsonPropertyName("offset")]
	public int? Offset { get; init; }

	/// <summary>How the page is sorted (<c>sort</c>).</summary>
	[JsonPropertyName("sort")]
	public IReadOnlyList<ListSort> Sort { get; init; } = [];
}
