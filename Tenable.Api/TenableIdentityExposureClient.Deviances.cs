using Tenable.Api.IdentityExposure.Interfaces;

namespace Tenable.Api;

public sealed partial class TenableIdentityExposureClient
{
	/// <summary>Deviances: the AD objects that do not comply with checkers.</summary>
	public IIdentityExposureDeviances Deviances => field ??= For<IIdentityExposureDeviances>();
}
