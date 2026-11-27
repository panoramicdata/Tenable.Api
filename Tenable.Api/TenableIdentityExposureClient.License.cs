using Tenable.Api.IdentityExposure.Interfaces;

namespace Tenable.Api;

public sealed partial class TenableIdentityExposureClient
{
	/// <summary>The installed license.</summary>
	public IIdentityExposureLicense License => field ??= For<IIdentityExposureLicense>();
}
