using Tenable.Api.IdentityExposure.Interfaces;

namespace Tenable.Api;

public sealed partial class TenableIdentityExposureClient
{
	/// <summary>The SAML single sign-on settings.</summary>
	public IIdentityExposureSamlConfiguration SamlConfiguration => field ??= For<IIdentityExposureSamlConfiguration>();
}
