using Tenable.Api.IdentityExposure.Interfaces;

namespace Tenable.Api;

public sealed partial class TenableIdentityExposureClient
{
	/// <summary>Secure Relays.</summary>
	public IIdentityExposureRelays Relays => field ??= For<IIdentityExposureRelays>();
}
