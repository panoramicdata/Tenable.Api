using Refit;

namespace Tenable.Api.Asm.Models;

/// <summary>Optional query parameters of <c>GET sources</c>.</summary>
public sealed class SourceListOptions
{
	/// <summary>How many sources to skip (<c>offset</c>).</summary>
	[AliasAs("offset")]
	public int? Offset { get; init; }

	/// <summary>The order (<c>sortby</c>): <c>abc</c>, <c>count</c>, <c>count_asc</c>, <c>txt_count</c>, <c>txt_count_asc</c> or <c>recency</c> (the default).</summary>
	[AliasAs("sortby")]
	public string? SortBy { get; init; }

	/// <summary>Text to find in source keywords (<c>search</c>).</summary>
	[AliasAs("search")]
	public string? Search { get; init; }
}
