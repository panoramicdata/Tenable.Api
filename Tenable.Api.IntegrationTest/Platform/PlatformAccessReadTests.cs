using Tenable.Api.Platform.Models.AccessControl;
using Tenable.Api.Platform.Models.Paging;

namespace Tenable.Api.IntegrationTest.Platform;

/// <summary>Read-only live tests of the Platform server, access control and activity log groups. Nothing here writes.</summary>
[Collection(TenableTestGroup.Name)]
public class PlatformAccessReadTests(TenableFixture fixture)
{
	[Fact]
	public async Task Server_StatusAndPropertiesAreRead()
	{
		var ct = TestContext.Current.CancellationToken;
		var status = await fixture.Cloud.Platform.Server.GetStatusAsync(ct);
		status.Status.Should().NotBeNullOrEmpty();

		var properties = await fixture.Cloud.Platform.Server.GetPropertiesAsync(ct);
		properties.ServerVersion.Should().NotBeNullOrEmpty();
	}

	[Fact]
	public async Task ApiSecurity_IsRead()
	{
		var settings = await fixture.Cloud.Platform.ApiSecurity.GetAsync(TestContext.Current.CancellationToken);

		settings.Should().NotBeNull();
	}

	[Fact]
	public async Task Users_AreListedAndRead()
	{
		var ct = TestContext.Current.CancellationToken;
		var list = await fixture.Cloud.Platform.Users.ListAsync(true, ct);
		list.Users.Should().NotBeEmpty("the API keys belong to a user");

		var first = list.Users[0];
		var user = await fixture.Cloud.Platform.Users.GetAsync(first.Uuid!, ct);
		user.Uuid.Should().Be(first.Uuid);

		var roles = await fixture.Cloud.Platform.Users.GetRolesAsync(first.Uuid!, ct);
		roles.UserUuid.Should().Be(first.Uuid);

		var authorizations = await fixture.Cloud.Platform.Users.GetAuthorizationsAsync(first.Uuid!, ct);
		authorizations.UserUuid.Should().Be(first.Uuid);
	}

	[Fact]
	public async Task UserGroups_AreListedWithMembers()
	{
		var ct = TestContext.Current.CancellationToken;
		var list = await fixture.Cloud.Platform.UserGroups.ListAsync(ct);
		list.Groups.Should().NotBeEmpty("every container has the All Users group");

		var users = await fixture.Cloud.Platform.UserGroups.ListUsersAsync(list.Groups[0].Uuid!, ct);
		users.Users.Should().OnlyContain(u => !string.IsNullOrEmpty(u.Uuid));
	}

	[Fact]
	public async Task Roles_AreListedAndRead()
	{
		var ct = TestContext.Current.CancellationToken;
		var roles = await fixture.Cloud.Platform.Roles.ListAsync(ct);
		roles.Should().NotBeEmpty("every container has the standard roles");

		var role = await fixture.Cloud.Platform.Roles.GetAsync(roles[0].Uuid!, ct);
		role.Uuid.Should().Be(roles[0].Uuid);

		var privileges = await fixture.Cloud.Platform.Roles.ListPermissionsAsync(ct);
		privileges.Should().OnlyContain(p => !string.IsNullOrEmpty(p.RolePermissionString));
	}

	[Fact]
	public async Task AccessPermissions_AreListedAndRead()
	{
		var ct = TestContext.Current.CancellationToken;
		var list = await fixture.Cloud.Platform.AccessPermissions.ListAsync(ct);
		list.Permissions.Should().NotBeEmpty("every container has the administrators' permission");

		var permission = await fixture.Cloud.Platform.AccessPermissions.GetAsync(list.Permissions[0].PermissionUuid!, ct);
		permission.PermissionUuid.Should().Be(list.Permissions[0].PermissionUuid);

		var mine = await fixture.Cloud.Platform.AccessPermissions.ListForCurrentUserAsync(ct);
		mine.PermissionsAvailable.Should().BeEmpty();
	}

	[Fact]
	public async Task AccessPermissions_ForAUserAndGroupAreRead()
	{
		var ct = TestContext.Current.CancellationToken;
		var users = await fixture.Cloud.Platform.Users.ListAsync(null, ct);
		var forUser = await fixture.Cloud.Platform.AccessPermissions.ListForUserAsync(users.Users[0].Uuid!, ct);
		forUser.Should().NotBeNull();

		var groups = await fixture.Cloud.Platform.UserGroups.ListAsync(ct);
		var forGroup = await fixture.Cloud.Platform.AccessPermissions.ListForUserGroupAsync(groups.Groups[0].Uuid!, ct);
		forGroup.Should().NotBeNull();
	}

	[Fact]
	public async Task ActivityLog_IsListed()
	{
		var page = await fixture.Cloud.Platform.ActivityLog.ListAsync(
			new PlatformFilteredListOptions { Limit = 5, Sort = "received:desc" }, TestContext.Current.CancellationToken);

		page.Events.Should().HaveCountLessThanOrEqualTo(5);
	}

	[Fact]
	public async Task ObjectPermissions_OfAnAgentGroupAreRead()
	{
		var ct = TestContext.Current.CancellationToken;
		var groups = await fixture.Cloud.Platform.AgentGroups.ListAsync(ct);
		if (groups.Groups.FirstOrDefault(g => g.Id is not null) is { } group)
		{
			var acl = await fixture.Cloud.Platform.ObjectPermissions.GetAsync(AclObjectType.AgentGroup, group.Id!.Value, ct);
			acl.Acls.Should().NotBeEmpty();
		}
	}
}
