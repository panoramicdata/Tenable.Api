using System.Text.Json.Serialization;
using Tenable.Api.Platform.Models.Queries;

namespace Tenable.Api.Platform.Models.Tags;

/// <summary>One page of tag categories (<c>GET tags/categories</c>).</summary>
public sealed class TagCategoryList
{
	/// <summary>The categories (<c>categories</c>).</summary>
	[JsonPropertyName("categories")]
	public IReadOnlyList<TagCategory> Categories { get; init; } = [];

	/// <summary>The paging state (<c>pagination</c>).</summary>
	[JsonPropertyName("pagination")]
	public ListPagination? Pagination { get; init; }
}
