using Refit;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>Optional query parameters of <c>GET api/profiles/{profileId}/alerts</c>.</summary>
public sealed class AlertListOptions : PageOptions
{
	/// <summary>Whether to include archived alerts (<c>archived</c>); Tenable excludes them by default.</summary>
	[AliasAs("archived")]
	public bool? Archived { get; init; }

	/// <summary>
	/// Whether to include alerts that have been read (<c>read</c>); <see langword="false"/> returns only unread alerts.
	/// Tenable includes them by default.
	/// </summary>
	[AliasAs("read")]
	public bool? Read { get; init; }
}
