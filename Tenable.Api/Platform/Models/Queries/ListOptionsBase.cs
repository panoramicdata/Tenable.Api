using Refit;

namespace Tenable.Api.Platform.Models.Queries;

/// <summary>The paging and sort query parameters shared by Platform lists.</summary>
public abstract class ListOptionsBase
{
	/// <summary>How many items to return (<c>limit</c>).</summary>
	[AliasAs("limit")]
	public int? Limit { get; init; }

	/// <summary>How many items to skip (<c>offset</c>).</summary>
	[AliasAs("offset")]
	public int? Offset { get; init; }

	/// <summary>The sort (<c>sort</c>), as <c>field:order</c>, such as <c>name:desc</c>.</summary>
	[AliasAs("sort")]
	public string? Sort { get; init; }
}
