using System.Text.Json.Serialization;

namespace Tenable.Api.ExposureManagement.Models;

/// <summary>A page of Exposure Management tags.</summary>
public sealed class TagSearchResult
{
	/// <summary>The tags (<c>data</c>).</summary>
	[JsonPropertyName("data")]
	public IReadOnlyList<ExposureTag> Data { get; init; } = [];

	/// <summary>The paging of the result set (<c>pagination</c>).</summary>
	[JsonPropertyName("pagination")]
	public ExposurePagination? Pagination { get; init; }
}
