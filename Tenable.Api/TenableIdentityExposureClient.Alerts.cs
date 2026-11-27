using Tenable.Api.IdentityExposure.Interfaces;

namespace Tenable.Api;

public sealed partial class TenableIdentityExposureClient
{
	/// <summary>Alerts raised by deviances.</summary>
	public IIdentityExposureAlerts Alerts => field ??= For<IIdentityExposureAlerts>();
}
