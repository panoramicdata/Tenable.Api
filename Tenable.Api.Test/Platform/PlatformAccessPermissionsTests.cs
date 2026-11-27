using System.Net;
using Tenable.Api.Platform.Models.AccessControl;
using static Tenable.Api.Test.Support.PlatformAccessControlTestKit;

namespace Tenable.Api.Test.Platform;

public class PlatformAccessPermissionsTests
{
	private const string Base = "/api/v3/access-control/permissions";

	private const string PermissionUuid = "c3d4e5f6-a7b8-9012-cdef-234567890abc";

	private const string RequestJson = """
		{"name":"Tag owner","actions":["CanUse","CanEdit"],"objects":[{"type":"Tag","uuid":"e5f6a7b8-c9d0-1234-ef56-7890abcdef12","name":"Location,Headquarters"}],"subjects":[{"type":"UserGroup","uuid":"00000000-0000-0000-0000-000000000000","name":"All Users"},{"type":"AllUsers"}]}
		""";

	private static readonly string AssignmentsJson = $$"""{"permissions_granted": [{{PermissionJson}}], "permissions_available": null}""";

	[Fact]
	public async Task List_GetsAndReadsPermissions()
	{
		var json = $$"""{"permissions": [{{PermissionJson}}]}""";
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.AccessPermissions.ListAsync(ct), json);
		call.ShouldBe(HttpMethod.Get, Base);

		var list = await ReadWhenReadOnlyAsync<TenableCloudClient, AccessPermissionList>((c, ct) => c.Platform.AccessPermissions.ListAsync(ct), json);
		list.Permissions.Should().ContainSingle().Which.Should().BeEquivalentTo(ExpectedPermission());
	}

	[Fact]
	public async Task Create_PostsPermission()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.AccessPermissions.CreateAsync(Request(), ct), PermissionJson);
		call.ShouldBe(HttpMethod.Post, Base, body: RequestJson);

		var created = await TestClient.ReadAsync<TenableCloudClient, AccessPermissionDetails>((c, ct) => c.Platform.AccessPermissions.CreateAsync(Request(), ct), PermissionJson);
		created.Should().BeEquivalentTo(ExpectedPermission());
	}

	[Fact]
	public async Task Get_GetsPermission()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.AccessPermissions.GetAsync(PermissionUuid, ct), PermissionJson);
		call.ShouldBe(HttpMethod.Get, $"{Base}/{PermissionUuid}");
	}

	[Fact]
	public async Task Update_PutsWholePermission()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.AccessPermissions.UpdateAsync(PermissionUuid, Request(), ct), "");
		call.ShouldBe(HttpMethod.Put, $"{Base}/{PermissionUuid}", body: RequestJson);
	}

	[Fact]
	public async Task Delete_DeletesPermission()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.AccessPermissions.DeleteAsync(PermissionUuid, ct), "");
		call.ShouldBe(HttpMethod.Delete, $"{Base}/{PermissionUuid}");
	}

	[Fact]
	public async Task ListForUserGroup_GetsAndReadsAssignments()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.AccessPermissions.ListForUserGroupAsync("f6a7b8c9-d0e1-2345-f678-90abcdef1234", ct), AssignmentsJson);
		call.ShouldBe(HttpMethod.Get, $"{Base}/user-groups/f6a7b8c9-d0e1-2345-f678-90abcdef1234");

		var assignments = await TestClient.ReadAsync<TenableCloudClient, AccessPermissionAssignments>((c, ct) => c.Platform.AccessPermissions.ListForUserGroupAsync("g", ct), AssignmentsJson);
		assignments.PermissionsGranted.Should().ContainSingle().Which.Should().BeEquivalentTo(ExpectedPermission());
		assignments.PermissionsAvailable.Should().BeEmpty("a null list keeps its empty default");
	}

	[Fact]
	public async Task ListForUser_GetsAssignments()
	{
		var json = $$"""{"permissions_granted": [], "permissions_available": [{{PermissionJson}}]}""";
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.AccessPermissions.ListForUserAsync(UserUuid, ct), json);
		call.ShouldBe(HttpMethod.Get, $"{Base}/users/{UserUuid}");

		var assignments = await TestClient.ReadAsync<TenableCloudClient, AccessPermissionAssignments>((c, ct) => c.Platform.AccessPermissions.ListForUserAsync(UserUuid, ct), json);
		assignments.PermissionsAvailable.Should().ContainSingle().Which.Should().BeEquivalentTo(ExpectedPermission());
	}

	[Fact]
	public async Task ListForCurrentUser_GetsMyAssignments()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.AccessPermissions.ListForCurrentUserAsync(ct), AssignmentsJson);
		call.ShouldBe(HttpMethod.Get, $"{Base}/users/me");
	}

	[Fact]
	public async Task Writes_AreRefusedWhenReadOnly()
	{
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.Platform.AccessPermissions.CreateAsync(Request(), ct), "POST", Base);
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.Platform.AccessPermissions.UpdateAsync("p", Request(), ct), "PUT", $"{Base}/p");
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.Platform.AccessPermissions.DeleteAsync("p", ct), "DELETE", $"{Base}/p");
	}

	[Fact]
	public Task NotFound_RaisesApiException()
		=> TestClient.ShouldFailAsync<TenableCloudClient>(
			(c, ct) => c.Platform.AccessPermissions.GetAsync(PermissionUuid, ct),
			HttpStatusCode.NotFound,
			"""{"error": "Permission not found"}""",
			"Permission not found");

	private static AccessPermissionRequest Request() => new()
	{
		Name = "Tag owner",
		Actions = ["CanUse", "CanEdit"],
		Objects = [new PermissionObject { Type = PermissionObjectType.Tag, Uuid = "e5f6a7b8-c9d0-1234-ef56-7890abcdef12", Name = "Location,Headquarters" }],
		Subjects =
		[
			new PermissionSubject { Type = PermissionSubjectType.UserGroup, Uuid = "00000000-0000-0000-0000-000000000000", Name = "All Users" },
			new PermissionSubject { Type = PermissionSubjectType.AllUsers }
		]
	};
}
