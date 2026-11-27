using Tenable.Api.IdentityExposure.Interfaces;

namespace Tenable.Api;

public sealed partial class TenableIdentityExposureClient
{
	/// <summary>The reasons checkers flag AD objects as deviant.</summary>
	public IIdentityExposureReasons Reasons => field ??= For<IIdentityExposureReasons>();
}
