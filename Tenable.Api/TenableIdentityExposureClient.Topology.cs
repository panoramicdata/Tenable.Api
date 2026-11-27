using Tenable.Api.IdentityExposure.Interfaces;

namespace Tenable.Api;

public sealed partial class TenableIdentityExposureClient
{
	/// <summary>The forests, domains and trusts of security profiles.</summary>
	public IIdentityExposureTopology Topology => field ??= For<IIdentityExposureTopology>();
}
