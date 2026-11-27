using Tenable.Api.Platform.Interfaces;

namespace Tenable.Api.Platform;

public sealed partial class PlatformApi
{
	/// <summary>The IP addresses allowed to use the API.</summary>
	public IPlatformApiSecurity ApiSecurity => field ??= Client.For<IPlatformApiSecurity>();

	/// <summary>The access control lists of agent groups, policies, scans, scanners and scanner groups.</summary>
	public IPlatformObjectPermissions ObjectPermissions => field ??= Client.For<IPlatformObjectPermissions>();

	/// <summary>Users: accounts, roles, sign-in methods, API keys, passwords and two-factor authentication.</summary>
	public IPlatformUsers Users => field ??= Client.For<IPlatformUsers>();

	/// <summary>User groups and their members.</summary>
	public IPlatformUserGroups UserGroups => field ??= Client.For<IPlatformUserGroups>();

	/// <summary>Standard and custom roles, and the privileges a role can grant.</summary>
	public IPlatformRoles Roles => field ??= Client.For<IPlatformRoles>();

	/// <summary>Permissions: actions granted to users and groups on tags and assets.</summary>
	public IPlatformAccessPermissions AccessPermissions => field ??= Client.For<IPlatformAccessPermissions>();
}
