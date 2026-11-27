using Refit;
using Tenable.Api.Platform.Models.AccessControl;

namespace Tenable.Api.Platform.Interfaces;

/// <summary>The IP addresses allowed to use the API (<c>access-control/v1/api-security-settings</c>).</summary>
public interface IPlatformApiSecurity
{
	/// <summary>Gets the IPv4 and IPv6 addresses allowed to use the API (<c>GET access-control/v1/api-security-settings</c>).</summary>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The allowed addresses.</returns>
	/// <remarks>Requires the Administrator [64] user role or the <c>PS.ACCT_MGMT.AM_ACCESS_CONTROL.READ</c> privilege.</remarks>
	[Get("access-control/v1/api-security-settings")]
	Task<ApiSecuritySettings> GetAsync(CancellationToken cancellationToken);

	/// <summary>Replaces the addresses allowed to use the API (<c>PUT access-control/v1/api-security-settings</c>).</summary>
	/// <param name="settings">The allowed IPv4 and IPv6 addresses.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A task that completes when the addresses are saved.</returns>
	/// <remarks>
	/// Requires the Administrator [64] user role or the <c>PS.ACCT_MGMT.AM_ACCESS_CONTROL.EDIT</c> privilege. Set both
	/// lists unless your network uses only one IP version: a client may connect over either, and a wrong list locks API
	/// users out until an administrator fixes it in the user interface.
	/// </remarks>
	[Put("access-control/v1/api-security-settings")]
	Task UpdateAsync([Body] ApiSecuritySettings settings, CancellationToken cancellationToken);
}
