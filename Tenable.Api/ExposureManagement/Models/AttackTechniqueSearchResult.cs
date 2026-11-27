using System.Text.Json.Serialization;

namespace Tenable.Api.ExposureManagement.Models;

/// <summary>A page of top attack techniques.</summary>
public sealed class AttackTechniqueSearchResult
{
	/// <summary>The attack techniques (<c>data</c>).</summary>
	[JsonPropertyName("data")]
	public IReadOnlyList<AttackTechnique> Data { get; init; } = [];

	/// <summary>The paging of the result set (<c>pagination</c>).</summary>
	[JsonPropertyName("pagination")]
	public ExposurePagination? Pagination { get; init; }
}
