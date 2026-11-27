using Refit;

namespace Tenable.Api.Asm.Models;

/// <summary>Optional query parameters of <c>GET inventories/list</c>.</summary>
public sealed class InventoryListOptions : AsmSortOptions
{
	/// <summary>How many inventories to return (<c>limit</c>); Tenable's default is 25.</summary>
	[AliasAs("limit")]
	public int? Limit { get; init; }

	/// <summary>Text to find in inventory names (<c>search</c>).</summary>
	[AliasAs("search")]
	public string? Search { get; init; }

	/// <summary>Whether to include suggestion counts (<c>include_suggestion_count</c>).</summary>
	[AliasAs("include_suggestion_count")]
	public bool? IncludeSuggestionCount { get; init; }
}
