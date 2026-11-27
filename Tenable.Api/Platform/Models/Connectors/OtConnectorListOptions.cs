using Refit;

namespace Tenable.Api.Platform.Models.Connectors;

/// <summary>Optional query parameters of <c>GET sensors/{type}</c>.</summary>
public sealed class OtConnectorListOptions
{
	/// <summary>The field to sort by (<c>sortBy</c>): <c>id</c>, <c>name</c>, <c>created</c>, <c>modified</c> or <c>lastAuth</c>.</summary>
	[AliasAs("sortBy")]
	public string? SortBy { get; init; }

	/// <summary>The direction (<c>orderBy</c>): <c>asc</c> or <c>desc</c>.</summary>
	[AliasAs("orderBy")]
	public string? OrderBy { get; init; }

	/// <summary>How many connectors to return (<c>limit</c>).</summary>
	[AliasAs("limit")]
	public int? Limit { get; init; }

	/// <summary>The previous page's <see cref="OtConnectorList.ExclusiveStartKey"/> (<c>exclusiveStartKey</c>).</summary>
	[AliasAs("exclusiveStartKey")]
	public string? ExclusiveStartKey { get; init; }

	/// <summary>The previous page's <see cref="OtConnectorList.ExclusiveStartSortKey"/> (<c>exclusiveStartSortKey</c>).</summary>
	[AliasAs("exclusiveStartSortKey")]
	public string? ExclusiveStartSortKey { get; init; }
}
