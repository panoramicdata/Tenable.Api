using Tenable.Api.IdentityExposure.Interfaces;

namespace Tenable.Api;

public sealed partial class TenableIdentityExposureClient
{
	/// <summary>The details sent to Tenable Cloud with usage statistics.</summary>
	public IIdentityExposureCloudStatistics CloudStatistics => field ??= For<IIdentityExposureCloudStatistics>();
}
