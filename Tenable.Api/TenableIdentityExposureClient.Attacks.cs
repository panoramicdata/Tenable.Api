using Tenable.Api.IdentityExposure.Interfaces;

namespace Tenable.Api;

public sealed partial class TenableIdentityExposureClient
{
	/// <summary>The attacks detected for security profiles.</summary>
	public IIdentityExposureAttacks Attacks => field ??= For<IIdentityExposureAttacks>();
}
