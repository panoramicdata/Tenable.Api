using Tenable.Api.IdentityExposure.Interfaces;

namespace Tenable.Api;

public sealed partial class TenableIdentityExposureClient
{
	/// <summary>The version and host name of the instance.</summary>
	public IIdentityExposureAbout About => field ??= For<IIdentityExposureAbout>();
}
