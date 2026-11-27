using Tenable.Api.IdentityExposure.Interfaces;

namespace Tenable.Api;

public sealed partial class TenableIdentityExposureClient
{
	/// <summary>Email notifiers.</summary>
	public IIdentityExposureEmailNotifiers EmailNotifiers => field ??= For<IIdentityExposureEmailNotifiers>();
}
