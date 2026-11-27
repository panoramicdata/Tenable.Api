using Tenable.Api.IdentityExposure.Interfaces;

namespace Tenable.Api;

public sealed partial class TenableIdentityExposureClient
{
	/// <summary>The checkers (Indicators of Exposure).</summary>
	public IIdentityExposureCheckers Checkers => field ??= For<IIdentityExposureCheckers>();
}
