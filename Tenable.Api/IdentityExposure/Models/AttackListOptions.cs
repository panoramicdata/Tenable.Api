using Refit;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>
/// Optional query parameters of <c>GET api/profiles/{profileId}/attacks</c> and its CSV export
/// (<c>GET api/profiles/{profileId}/attacks/export</c>).
/// </summary>
public sealed class AttackListOptions
{
	/// <summary>Only attacks detected by these attack types (<c>attackTypeIds</c>, repeated).</summary>
	[AliasAs("attackTypeIds")]
	[Query(CollectionFormat.Multi)]
	public IReadOnlyList<int>? AttackTypeIds { get; init; }

	/// <summary>Only attacks from this moment on (<c>dateStart</c>).</summary>
	[AliasAs("dateStart")]
	public DateTimeOffset? DateStart { get; init; }

	/// <summary>Only attacks up to this moment (<c>dateEnd</c>).</summary>
	[AliasAs("dateEnd")]
	public DateTimeOffset? DateEnd { get; init; }

	/// <summary>Whether to include closed attacks (<c>includeClosed</c>).</summary>
	[AliasAs("includeClosed")]
	public bool? IncludeClosed { get; init; }

	/// <summary>The maximum number of attacks to return (<c>limit</c>).</summary>
	[AliasAs("limit")]
	public int? Limit { get; init; }

	/// <summary>The sort direction (<c>order</c>).</summary>
	[AliasAs("order")]
	public SortDirection? Order { get; init; }

	/// <summary>Only attacks that match this text (<c>search</c>).</summary>
	[AliasAs("search")]
	public string? Search { get; init; }
}
