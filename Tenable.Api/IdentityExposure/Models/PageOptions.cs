using Refit;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>
/// The paging query parameters shared by Identity Exposure lists and searches. Pages start at 1; the largest page size
/// is typically 500. Leave a property <see langword="null"/> for Tenable's default.
/// </summary>
public class PageOptions
{
	/// <summary>The page of results to return, starting at 1 (<c>page</c>).</summary>
	[AliasAs("page")]
	public int? Page { get; init; }

	/// <summary>The maximum number of results per page (<c>perPage</c>).</summary>
	[AliasAs("perPage")]
	public int? PerPage { get; init; }
}
