using System.Net;
using Tenable.Api.Platform.Models.AccessControl;
using static Tenable.Api.Test.Support.PlatformAccessControlTestKit;

namespace Tenable.Api.Test.Platform;

public class PlatformUserGroupsTests
{
	private const string GroupUuid = "d4e5f6a7-b8c9-0123-def4-567890abcdef";

	private const string GroupJson = """
		{"uuid": "d4e5f6a7-b8c9-0123-def4-567890abcdef", "managed_by_saml": true, "name": "Engineering Team", "id": 1130088,
		"container_uuid": "c1d2e3f4-a5b6-7890-cdef-123456789abc", "user_count": 5}
		""";

	private const string AllUsersJson = """
		{"uuid": "00000000-0000-0000-0000-000000000000", "immutable": true, "membership_fixed": true, "name": "All Users", "user_count": 19, "id": 0,
		"container_uuid": "c1d2e3f4-a5b6-7890-cdef-123456789abc"}
		""";

	[Fact]
	public async Task List_GetsAndReadsGroups()
	{
		var json = $$"""{"groups": [{{GroupJson}}, {{AllUsersJson}}]}""";
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.UserGroups.ListAsync(ct), json);
		call.ShouldBe(HttpMethod.Get, "/groups");

		var list = await ReadWhenReadOnlyAsync<TenableCloudClient, UserGroupList>((c, ct) => c.Platform.UserGroups.ListAsync(ct), json);
		list.Groups.Should().BeEquivalentTo(
		[
			ExpectedGroup(),
			new UserGroup
			{
				Uuid = "00000000-0000-0000-0000-000000000000",
				Immutable = true,
				MembershipFixed = true,
				Name = "All Users",
				UserCount = 19,
				Id = 0,
				ContainerUuid = "c1d2e3f4-a5b6-7890-cdef-123456789abc"
			}
		]);
	}

	[Fact]
	public async Task Create_PostsGroup()
	{
		var request = new UserGroupRequest { Name = "Engineering Team", ManagedBySaml = true };
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.UserGroups.CreateAsync(request, ct), GroupJson);
		call.ShouldBe(HttpMethod.Post, "/groups", body: """{"name":"Engineering Team","managed_by_saml":true}""");

		var group = await TestClient.ReadAsync<TenableCloudClient, UserGroup>((c, ct) => c.Platform.UserGroups.CreateAsync(request, ct), GroupJson);
		group.Should().BeEquivalentTo(ExpectedGroup());
	}

	[Fact]
	public async Task Update_PutsGroupWithoutUnsetSamlSetting()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.UserGroups.UpdateAsync(GroupUuid, new UserGroupRequest { Name = "Engineering" }, ct), GroupJson);
		call.ShouldBe(HttpMethod.Put, $"/groups/{GroupUuid}", body: """{"name":"Engineering"}""");
	}

	[Fact]
	public async Task Delete_DeletesGroup()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.UserGroups.DeleteAsync("1130088", ct), "{}");
		call.ShouldBe(HttpMethod.Delete, "/groups/1130088");
	}

	[Fact]
	public async Task ListUsers_GetsAndReadsUsers()
	{
		var json = $$"""{"users": [{{UserJson}}]}""";
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.UserGroups.ListUsersAsync(GroupUuid, ct), json);
		call.ShouldBe(HttpMethod.Get, $"/groups/{GroupUuid}/users");

		var users = await TestClient.ReadAsync<TenableCloudClient, UserList>((c, ct) => c.Platform.UserGroups.ListUsersAsync(GroupUuid, ct), json);
		users.Users.Should().ContainSingle().Which.Should().BeEquivalentTo(ExpectedUser());
	}

	[Fact]
	public async Task AddUser_PostsMembership()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.UserGroups.AddUserAsync(GroupUuid, UserUuid, ct), "{}");
		call.ShouldBe(HttpMethod.Post, $"/groups/{GroupUuid}/users/{UserUuid}");
	}

	[Fact]
	public async Task RemoveUser_DeletesMembership()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.UserGroups.RemoveUserAsync(GroupUuid, UserUuid, ct), "{}");
		call.ShouldBe(HttpMethod.Delete, $"/groups/{GroupUuid}/users/{UserUuid}");
	}

	[Fact]
	public async Task Writes_AreRefusedWhenReadOnly()
	{
		var request = new UserGroupRequest { Name = "x" };
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.Platform.UserGroups.CreateAsync(request, ct), "POST", "groups");
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.Platform.UserGroups.UpdateAsync("g", request, ct), "PUT", "groups/g");
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.Platform.UserGroups.DeleteAsync("g", ct), "DELETE", "groups/g");
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.Platform.UserGroups.AddUserAsync("g", "u", ct), "POST", "groups/g/users/u");
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.Platform.UserGroups.RemoveUserAsync("g", "u", ct), "DELETE", "groups/g/users/u");
	}

	[Fact]
	public Task Conflict_RaisesApiException()
		=> TestClient.ShouldFailAsync<TenableCloudClient>(
			(c, ct) => c.Platform.UserGroups.DeleteAsync(GroupUuid, ct),
			HttpStatusCode.Conflict,
			"""{"error": "Group still has users"}""",
			"Group still has users");

	private static UserGroup ExpectedGroup() => new()
	{
		Uuid = GroupUuid,
		ManagedBySaml = true,
		Name = "Engineering Team",
		Id = 1130088,
		ContainerUuid = "c1d2e3f4-a5b6-7890-cdef-123456789abc",
		UserCount = 5
	};
}
