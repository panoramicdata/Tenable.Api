using Tenable.Api.IdentityExposure.Interfaces;

namespace Tenable.Api;

public sealed partial class TenableIdentityExposureClient
{
	/// <summary>The current user's preferences.</summary>
	public IIdentityExposurePreferences Preferences => field ??= For<IIdentityExposurePreferences>();
}
