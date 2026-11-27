using System.Text.Json.Serialization;

namespace Tenable.Api.ExposureManagement.Models;

/// <summary>A page of top attack paths.</summary>
public sealed class AttackPathSearchResult
{
	/// <summary>The attack paths (<c>data</c>).</summary>
	[JsonPropertyName("data")]
	public IReadOnlyList<AttackPathVector> Data { get; init; } = [];

	/// <summary>The paging of the result set (<c>pagination</c>).</summary>
	[JsonPropertyName("pagination")]
	public ExposurePagination? Pagination { get; init; }
}
