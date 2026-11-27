using Refit;

namespace Tenable.Api.ExposureManagement.Models;

/// <summary>Optional paging and sorting query parameters of the Exposure Management searches.</summary>
public class ExposurePageOptions
{
	/// <summary>How many records to skip; Tenable's default is 0 (<c>offset</c>).</summary>
	[AliasAs("offset")]
	public int? Offset { get; init; }

	/// <summary>How many records to return (<c>limit</c>).</summary>
	[AliasAs("limit")]
	public int? Limit { get; init; }

	/// <summary>The property and direction to sort by, as <c>property:direction</c>, such as <c>name:asc</c> (<c>sort</c>).</summary>
	[AliasAs("sort")]
	public string? Sort { get; init; }
}
