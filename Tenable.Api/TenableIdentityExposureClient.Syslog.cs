using Tenable.Api.IdentityExposure.Interfaces;

namespace Tenable.Api;

public sealed partial class TenableIdentityExposureClient
{
	/// <summary>Syslog notifiers.</summary>
	public IIdentityExposureSyslogs Syslogs => field ??= For<IIdentityExposureSyslogs>();
}
