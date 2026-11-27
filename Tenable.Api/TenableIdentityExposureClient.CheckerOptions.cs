using Tenable.Api.IdentityExposure.Interfaces;

namespace Tenable.Api;

public sealed partial class TenableIdentityExposureClient
{
	/// <summary>The options of checkers in security profiles.</summary>
	public IIdentityExposureCheckerOptions CheckerOptions => field ??= For<IIdentityExposureCheckerOptions>();
}
