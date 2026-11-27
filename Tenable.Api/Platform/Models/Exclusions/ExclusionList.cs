using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Exclusions;

/// <summary>The scan exclusions (<c>GET exclusions</c>).</summary>
public sealed class ExclusionList
{
	/// <summary>The exclusions (<c>exclusions</c>).</summary>
	[JsonPropertyName("exclusions")]
	public IReadOnlyList<Exclusion> Exclusions { get; init; } = [];

	/// <summary>The paging details (<c>pagination</c>); absent when the request set no limit, offset or sort.</summary>
	[JsonPropertyName("pagination")]
	public ExclusionPagination? Pagination { get; init; }
}
