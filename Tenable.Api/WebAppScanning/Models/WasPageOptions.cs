using Refit;

namespace Tenable.Api.WebAppScanning.Models;

/// <summary>Optional paging and sorting query parameters of the Web App Scanning lists and searches.</summary>
public sealed class WasPageOptions
{
	/// <summary>How many records to return; Tenable's default is 10 (<c>limit</c>).</summary>
	[AliasAs("limit")]
	public int? Limit { get; init; }

	/// <summary>How many records to skip; Tenable's default is 0 (<c>offset</c>).</summary>
	[AliasAs("offset")]
	public int? Offset { get; init; }

	/// <summary>The fields and directions to sort by, such as <c>name:desc,started_at:asc</c> (<c>sort</c>).</summary>
	[AliasAs("sort")]
	public string? Sort { get; init; }
}
