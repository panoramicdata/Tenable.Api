using Tenable.Api.IdentityExposure.Interfaces;

namespace Tenable.Api;

public sealed partial class TenableIdentityExposureClient
{
	/// <summary>The directories (Active Directory domains).</summary>
	public IIdentityExposureDirectories Directories => field ??= For<IIdentityExposureDirectories>();
}
