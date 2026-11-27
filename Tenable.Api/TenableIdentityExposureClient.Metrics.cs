using Tenable.Api.IdentityExposure.Interfaces;

namespace Tenable.Api;

public sealed partial class TenableIdentityExposureClient
{
	/// <summary>The instance's operational metrics.</summary>
	public IIdentityExposureMetrics Metrics => field ??= For<IIdentityExposureMetrics>();
}
