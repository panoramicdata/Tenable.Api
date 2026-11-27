using Refit;

namespace Tenable.Api.Platform.Models.Paging;

/// <summary>The paging and sorting query parameters shared by Platform list operations.</summary>
public class PlatformListOptions
{
	/// <summary>How many records to return (<c>limit</c>); each operation documents its default and maximum.</summary>
	[AliasAs("limit")]
	public int? Limit { get; init; }

	/// <summary>How many records to skip (<c>offset</c>); Tenable's default is 0.</summary>
	[AliasAs("offset")]
	public int? Offset { get; init; }

	/// <summary>
	/// The sort order (<c>sort</c>), as <c>field:asc</c> or <c>field:desc</c>; some operations accept several pairs
	/// separated by commas.
	/// </summary>
	[AliasAs("sort")]
	public string? Sort { get; init; }
}
