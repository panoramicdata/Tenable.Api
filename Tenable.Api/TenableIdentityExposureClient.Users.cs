using Tenable.Api.IdentityExposure.Interfaces;

namespace Tenable.Api;

public sealed partial class TenableIdentityExposureClient
{
	/// <summary>User accounts and signing in.</summary>
	public IIdentityExposureUsers Users => field ??= For<IIdentityExposureUsers>();
}
