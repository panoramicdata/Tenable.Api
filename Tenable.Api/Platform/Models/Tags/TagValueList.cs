using System.Text.Json.Serialization;
using Tenable.Api.Platform.Models.Queries;

namespace Tenable.Api.Platform.Models.Tags;

/// <summary>One page of tag values (<c>GET tags/values</c>).</summary>
public sealed class TagValueList
{
	/// <summary>The values (<c>values</c>).</summary>
	[JsonPropertyName("values")]
	public IReadOnlyList<TagValue> Values { get; init; } = [];

	/// <summary>The paging state (<c>pagination</c>).</summary>
	[JsonPropertyName("pagination")]
	public ListPagination? Pagination { get; init; }
}
