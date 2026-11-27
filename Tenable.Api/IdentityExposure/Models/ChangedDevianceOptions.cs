using Refit;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>Optional query parameters of <c>GET api/deviances/changed</c>.</summary>
public sealed class ChangedDevianceOptions
{
	/// <summary>
	/// The ID of the last deviance of the previous page, to return the next page (<c>lastIdentifierSeen</c>). The
	/// <see cref="PageLinks.Next"/> link of a page already carries it.
	/// </summary>
	[AliasAs("lastIdentifierSeen")]
	public int? LastIdentifierSeen { get; init; }

	/// <summary>How many deviances to return per page (<c>batchSize</c>); Tenable's default is 1000.</summary>
	[AliasAs("batchSize")]
	public int? BatchSize { get; init; }
}
