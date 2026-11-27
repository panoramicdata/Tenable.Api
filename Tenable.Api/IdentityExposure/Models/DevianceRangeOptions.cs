using Refit;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>
/// Optional query parameters that limit which deviances of an AD object are updated
/// (<c>PATCH api/profiles/{profileId}/checkers/{checkerId}/ad-objects/{adObjectId}/deviances</c>).
/// </summary>
public sealed class DevianceRangeOptions
{
	/// <summary>Only deviances with these reasons (<c>reasonIds</c>, repeated).</summary>
	[AliasAs("reasonIds")]
	[Query(CollectionFormat.Multi)]
	public IReadOnlyList<int>? ReasonIds { get; init; }

	/// <summary>Only deviances from this moment on (<c>dateStart</c>).</summary>
	[AliasAs("dateStart")]
	public DateTimeOffset? DateStart { get; init; }

	/// <summary>Only deviances up to this moment (<c>dateEnd</c>).</summary>
	[AliasAs("dateEnd")]
	public DateTimeOffset? DateEnd { get; init; }
}
