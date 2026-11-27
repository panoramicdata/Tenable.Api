using Tenable.Api.IdentityExposure.Interfaces;

namespace Tenable.Api;

public sealed partial class TenableIdentityExposureClient
{
	/// <summary>The widgets of dashboards.</summary>
	public IIdentityExposureWidgets Widgets => field ??= For<IIdentityExposureWidgets>();
}
