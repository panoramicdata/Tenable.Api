using Tenable.Api.IdentityExposure.Interfaces;

namespace Tenable.Api;

public sealed partial class TenableIdentityExposureClient
{
	/// <summary>The account lockout policy.</summary>
	public IIdentityExposureLockoutPolicy LockoutPolicy => field ??= For<IIdentityExposureLockoutPolicy>();
}
