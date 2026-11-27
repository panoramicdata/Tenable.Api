using Tenable.Api.IdentityExposure.Interfaces;

namespace Tenable.Api;

public sealed partial class TenableIdentityExposureClient
{
	/// <summary>Roles and their permissions.</summary>
	public IIdentityExposureRoles Roles => field ??= For<IIdentityExposureRoles>();
}
