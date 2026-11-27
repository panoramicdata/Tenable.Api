using System.Net;
using System.Text.Json;
using Tenable.Api.IdentityExposure.Models;
using static Tenable.Api.Test.Support.IdentityExposureTestKit;
using static Tenable.Api.Test.Support.RecordedCallAssertions;

namespace Tenable.Api.Test.IdentityExposure;

public class IdentityExposureRolesTests
{
	internal const string RoleJson = """
		{"id": 2, "name": "Auditor", "description": "Read-only access", "permissions": [{"entityName": "directory", "action": "read", "entityIds": [1, 3], "dynamicId": "self-user-id"}]}
		""";

	[Fact]
	public async Task List_SendsGetAndReadsRoles()
	{
		var call = await CaptureIeAsync((c, ct) => c.Roles.ListAsync(ct), "[]");
		call.ShouldBe(HttpMethod.Get, "/api/roles");

		var roles = await ReadMappedAsync((c, ct) => c.Roles.ListAsync(ct), $"[{RoleJson}]");
		var permission = roles.Should().ContainSingle().Which.Permissions.Should().ContainSingle().Subject;
		permission.EntityIds!.Select(id => id.GetInt32()).Should().Equal(1, 3);
	}

	[Fact]
	public async Task Create_PostsArrayOfRoles()
	{
		var call = await CaptureIeAsync((c, ct) => c.Roles.CreateAsync([new RoleCreateRequest { Name = "Auditor", Description = "Read-only access" }], ct), $"[{RoleJson}]");
		call.ShouldBe(HttpMethod.Post, "/api/roles", body: """[{"name":"Auditor","description":"Read-only access"}]""");
	}

	[Fact]
	public async Task Get_SendsIdAndReadsRole()
	{
		var call = await CaptureIeAsync((c, ct) => c.Roles.GetAsync(2, ct), RoleJson);
		call.ShouldBe(HttpMethod.Get, "/api/roles/2");

		var role = await ReadMappedAsync((c, ct) => c.Roles.GetAsync(2, ct), RoleJson);
		role.Name.Should().Be("Auditor");
	}

	[Fact]
	public async Task Update_PatchesOnlyTheGivenFields()
	{
		var call = await CaptureIeAsync((c, ct) => c.Roles.UpdateAsync(2, new RoleUpdateRequest { Name = "Auditors", Description = "Auditors" }, ct), RoleJson);
		call.ShouldBe(HttpMethod.Patch, "/api/roles/2", body: """{"name":"Auditors","description":"Auditors"}""");
	}

	[Fact]
	public async Task Delete_SendsDelete()
	{
		var call = await CaptureIeAsync((c, ct) => c.Roles.DeleteAsync(2, ct), "");
		call.ShouldBe(HttpMethod.Delete, "/api/roles/2");
	}

	[Fact]
	public async Task SetPermissions_PutsEveryPermission()
	{
		var call = await CaptureIeAsync((c, ct) => c.Roles.SetPermissionsAsync(2, Permissions(), ct), RoleJson);
		call.ShouldBe(HttpMethod.Put, "/api/roles/2/permissions", body: """[{"entityName":"directory","action":"read","entityIds":[1,3]},{"entityName":"user","action":"edit","dynamicId":"self-user-id"}]""");
	}

	[Fact]
	public async Task Copy_PostsName()
	{
		var call = await CaptureIeAsync((c, ct) => c.Roles.CopyAsync(2, new RoleCopyRequest { Name = "Auditor copy" }, ct), RoleJson);
		call.ShouldBe(HttpMethod.Post, "/api/roles/from/2", body: """{"name":"Auditor copy"}""");
	}

	[Fact]
	public async Task ListUserCreationDefaults_SendsGet()
	{
		var call = await CaptureIeAsync((c, ct) => c.Roles.ListUserCreationDefaultsAsync(ct), "[]");
		call.ShouldBe(HttpMethod.Get, "/api/roles/user-creation-defaults");
	}

	[Fact]
	public async Task Writes_AreRefusedWhenReadOnly()
	{
		await ShouldRefuseIeAsync((c, ct) => c.Roles.CreateAsync([], ct), "POST", "api/roles");
		await ShouldRefuseIeAsync((c, ct) => c.Roles.UpdateAsync(2, new RoleUpdateRequest(), ct), "PATCH", "api/roles/2");
		await ShouldRefuseIeAsync((c, ct) => c.Roles.DeleteAsync(2, ct), "DELETE", "api/roles/2");
		await ShouldRefuseIeAsync((c, ct) => c.Roles.SetPermissionsAsync(2, Permissions(), ct), "PUT", "api/roles/2/permissions");
		await ShouldRefuseIeAsync((c, ct) => c.Roles.CopyAsync(2, new RoleCopyRequest { Name = "x" }, ct), "POST", "api/roles/from/2");
	}

	[Fact]
	public Task Get_NotFound_RaisesApiException()
		=> ShouldFailIeAsync((c, ct) => c.Roles.GetAsync(99, ct), HttpStatusCode.NotFound, "Role not found");

	private static IReadOnlyList<RolePermissionEntry> Permissions() =>
	[
		new RolePermissionEntry { EntityName = "directory", Action = "read", EntityIds = [JsonSerializer.SerializeToElement(1), JsonSerializer.SerializeToElement(3)] },
		new RolePermissionEntry { EntityName = "user", Action = "edit", DynamicId = "self-user-id" }
	];
}
