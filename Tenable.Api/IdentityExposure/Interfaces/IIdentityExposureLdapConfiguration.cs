using Refit;
using Tenable.Api.IdentityExposure.Models;

namespace Tenable.Api.IdentityExposure.Interfaces;

/// <summary>The LDAP authentication settings (<c>api/ldap-configuration</c>).</summary>
public interface IIdentityExposureLdapConfiguration
{
	/// <summary>Gets the LDAP authentication settings (<c>GET api/ldap-configuration</c>).</summary>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The settings, which can include the search user's password.</returns>
	/// <remarks>Requires <c>read:ldap-configuration</c>.</remarks>
	[Get("api/ldap-configuration")]
	Task<LdapConfiguration> GetAsync(CancellationToken cancellationToken);

	/// <summary>Changes the LDAP authentication settings (<c>PATCH api/ldap-configuration</c>).</summary>
	/// <param name="request">The changes.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The settings after the change.</returns>
	/// <remarks>Requires <c>edit:ldap-configuration</c>. A wrong setting can stop LDAP users signing in.</remarks>
	[Patch("api/ldap-configuration")]
	Task<LdapConfiguration> UpdateAsync([Body] LdapConfigurationUpdateRequest request, CancellationToken cancellationToken);
}
