using Tenable.Api.IdentityExposure.Interfaces;

namespace Tenable.Api;

public sealed partial class TenableIdentityExposureClient
{
	/// <summary>The infrastructures (Active Directory forests).</summary>
	public IIdentityExposureInfrastructures Infrastructures => field ??= For<IIdentityExposureInfrastructures>();
}
