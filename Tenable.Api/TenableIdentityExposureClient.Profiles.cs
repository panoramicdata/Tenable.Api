using Tenable.Api.IdentityExposure.Interfaces;

namespace Tenable.Api;

public sealed partial class TenableIdentityExposureClient
{
	/// <summary>Security profiles.</summary>
	public IIdentityExposureProfiles Profiles => field ??= For<IIdentityExposureProfiles>();
}
