using System.Text.Json.Serialization;

namespace Tenable.Api.ExposureManagement.Models;

/// <summary>A page of exposure view cards.</summary>
public sealed class ExposureCardList
{
	/// <summary>The cards (<c>data</c>).</summary>
	[JsonPropertyName("data")]
	public IReadOnlyList<ExposureCardSummary> Data { get; init; } = [];

	/// <summary>The paging of the result set (<c>pagination</c>).</summary>
	[JsonPropertyName("pagination")]
	public ExposureCardPagination? Pagination { get; init; }
}
