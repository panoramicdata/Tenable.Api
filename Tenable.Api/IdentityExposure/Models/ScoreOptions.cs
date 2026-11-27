using Refit;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>Optional query parameters of <c>GET api/profiles/{profileId}/scores</c>; each limits the score calculation.</summary>
public sealed class ScoreOptions
{
	/// <summary>Only these directories (<c>directoryIds</c>, repeated).</summary>
	[AliasAs("directoryIds")]
	[Query(CollectionFormat.Multi)]
	public IReadOnlyList<int>? DirectoryIds { get; init; }

	/// <summary>Only these checkers (<c>checkerIds</c>, repeated).</summary>
	[AliasAs("checkerIds")]
	[Query(CollectionFormat.Multi)]
	public IReadOnlyList<int>? CheckerIds { get; init; }

	/// <summary>Only these reasons (<c>reasonIds</c>, repeated).</summary>
	[AliasAs("reasonIds")]
	[Query(CollectionFormat.Multi)]
	public IReadOnlyList<int>? ReasonIds { get; init; }
}
