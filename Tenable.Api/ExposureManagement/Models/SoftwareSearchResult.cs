using System.Text.Json.Serialization;

namespace Tenable.Api.ExposureManagement.Models;

/// <summary>A page of inventory software.</summary>
public sealed class SoftwareSearchResult
{
	/// <summary>The software (<c>data</c>).</summary>
	[JsonPropertyName("data")]
	public IReadOnlyList<InventorySoftware> Data { get; init; } = [];

	/// <summary>The paging of the result set (<c>pagination</c>).</summary>
	[JsonPropertyName("pagination")]
	public ExposurePagination? Pagination { get; init; }
}
