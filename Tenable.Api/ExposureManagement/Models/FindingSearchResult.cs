using System.Text.Json.Serialization;

namespace Tenable.Api.ExposureManagement.Models;

/// <summary>A page of inventory findings.</summary>
public sealed class FindingSearchResult
{
	/// <summary>The findings (<c>data</c>).</summary>
	[JsonPropertyName("data")]
	public IReadOnlyList<InventoryFinding> Data { get; init; } = [];

	/// <summary>The paging of the result set (<c>pagination</c>).</summary>
	[JsonPropertyName("pagination")]
	public ExposurePagination? Pagination { get; init; }
}
