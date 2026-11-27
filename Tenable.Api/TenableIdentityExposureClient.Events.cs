using Tenable.Api.IdentityExposure.Interfaces;

namespace Tenable.Api;

public sealed partial class TenableIdentityExposureClient
{
	/// <summary>Events: recorded changes to AD objects.</summary>
	public IIdentityExposureEvents Events => field ??= For<IIdentityExposureEvents>();
}
