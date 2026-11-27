using System.Text.Json.Serialization;
using Tenable.Api.Platform.Models.Queries;

namespace Tenable.Api.Platform.Models.Tags;

/// <summary>One page of a tag value's exclusions (<c>GET tags/values/{tag_value_uuid}/exclusions</c>).</summary>
public sealed class TagExclusionList
{
	/// <summary>The excluded assets (<c>excluded_targets</c>).</summary>
	[JsonPropertyName("excluded_targets")]
	public IReadOnlyList<TagExclusion> ExcludedTargets { get; init; } = [];

	/// <summary>The paging state (<c>pagination</c>).</summary>
	[JsonPropertyName("pagination")]
	public ListPagination? Pagination { get; init; }
}
