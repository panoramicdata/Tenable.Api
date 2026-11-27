using Tenable.Api.Platform.Interfaces;

namespace Tenable.Api.Platform;

public sealed partial class PlatformApi
{
	/// <summary>The IP addresses allowed to use the API.</summary>
	public IPlatformApiSecurity ApiSecurity => field ??= Client.For<IPlatformApiSecurity>();

	/// <summary>The access control lists of agent groups, policies, scans, scanners and scanner groups.</summary>
	public IPlatformObjectPermissions ObjectPermissions => field ??= Client.For<IPlatformObjectPermissions>();
}
