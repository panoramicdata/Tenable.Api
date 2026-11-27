using Tenable.Api.IdentityExposure.Interfaces;

namespace Tenable.Api;

public sealed partial class TenableIdentityExposureClient
{
	/// <summary>The current user's dashboards.</summary>
	public IIdentityExposureDashboards Dashboards => field ??= For<IIdentityExposureDashboards>();
}
