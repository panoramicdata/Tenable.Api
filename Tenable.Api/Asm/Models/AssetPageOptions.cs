using Refit;

namespace Tenable.Api.Asm.Models;

/// <summary>Optional query parameters of the ASM operations that return a page of assets.</summary>
public sealed class AssetPageOptions : AsmSortOptions
{
	/// <summary>The <see cref="AssetPage.SortAfter"/> of the previous page, for deep paging; when set, <see cref="AsmSortOptions.Offset"/> is ignored and totals are omitted (<c>after</c>).</summary>
	[AliasAs("after")]
	public string? After { get; init; }

	/// <summary>The asset properties to return, comma-separated (<c>columns</c>), such as <c>bd.original_hostname,bd.ip_address</c>.</summary>
	[AliasAs("columns")]
	public string? Columns { get; init; }
}
