using System.Text.Json.Serialization;

namespace Tenable.Api.ExposureManagement.Models;

/// <summary>A page of inventory assets.</summary>
public sealed class AssetSearchResult
{
	/// <summary>The assets (<c>data</c>).</summary>
	[JsonPropertyName("data")]
	public IReadOnlyList<InventoryAsset> Data { get; init; } = [];

	/// <summary>The paging of the result set (<c>pagination</c>).</summary>
	[JsonPropertyName("pagination")]
	public ExposurePagination? Pagination { get; init; }
}
