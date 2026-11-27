using Refit;

namespace Tenable.Api.Asm.Models;

/// <summary>Paging and sorting query parameters shared by ASM lists.</summary>
public abstract class AsmSortOptions
{
	/// <summary>How many items to skip (<c>offset</c>).</summary>
	[AliasAs("offset")]
	public int? Offset { get; init; }

	/// <summary>The column to sort by (<c>sortby</c>).</summary>
	[AliasAs("sortby")]
	public string? SortBy { get; init; }

	/// <summary>Ascending when <see langword="true"/> (Tenable's default), descending when <see langword="false"/> (<c>sortorder</c>).</summary>
	[AliasAs("sortorder")]
	public bool? SortAscending { get; init; }
}
