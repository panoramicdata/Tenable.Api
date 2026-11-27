using Tenable.Api.IdentityExposure.Interfaces;

namespace Tenable.Api;

public sealed partial class TenableIdentityExposureClient
{
	/// <summary>Active Directory objects, their changes, and the objects checkers flag as deviant.</summary>
	public IIdentityExposureAdObjects AdObjects => field ??= For<IIdentityExposureAdObjects>();
}
