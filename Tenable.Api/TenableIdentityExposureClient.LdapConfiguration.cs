using Tenable.Api.IdentityExposure.Interfaces;

namespace Tenable.Api;

public sealed partial class TenableIdentityExposureClient
{
	/// <summary>The LDAP authentication settings.</summary>
	public IIdentityExposureLdapConfiguration LdapConfiguration => field ??= For<IIdentityExposureLdapConfiguration>();
}
