using System.Net;
using Tenable.Api.Platform.Models.AccessControl;

namespace Tenable.Api.Test.Platform;

public class PlatformRolesTests
{
	private const string RoleUuid = "b2c3d4e5-f6a7-8901-bcde-f12345678901";

	private const string RoleJson = """
		{"name": "Security Analyst", "uuid": "b2c3d4e5-f6a7-8901-bcde-f12345678901", "description": "Read-only analysts.",
		"role_permission_strings": ["VM.TOGGLE_VM.USE", "VM.VM_SCAN.VM_SCAN.READ"], "type": "CUSTOM", "status": "ENABLED",
		"containerUuid": "c1d2e3f4-a5b6-7890-cdef-123456789abc"}
		""";

	private const string PermissionJson = """
		[{"role_permission_string": "WAS.SCAN_WAS.READ", "domain": "WAS", "sub_domain": "SCANS", "entity": "SCAN_WAS", "action": "READ",
		"category": "WEB_APP_SCANNING", "sub_category": "SCAN", "uuid": "f6a7b8c9-d0e1-2345-f678-90abcdef1234", "name": "WasScanWasRead",
		"direct_children": ["WAS.TOGGLE_WAS.USE"], "direct_parents": ["WAS.SCAN_WAS.MANAGE"],
		"included_role_permissions": ["TIO_BACKEND.ASSET.READ", "WAS.TOGGLE_WAS.USE"], "including_role_permissions": ["WAS.SCAN_WAS.IMPORT"],
		"equivalents": ["VM.VM_SCAN.VM_SCAN.READ"], "is_category_toggle": false, "is_sub_category_toggle": true, "is_category_default": false,
		"is_sub_category_default": true, "is_row_selectable": true}]
		""";

	[Fact]
	public async Task ListPermissions_GetsAndReadsPrivileges()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.Roles.ListPermissionsAsync(ct), PermissionJson);
		call.ShouldBe(HttpMethod.Get, "/access-control/v1/role-permissions");

		var permissions = await TestClient.ReadAsync<TenableCloudClient, IReadOnlyList<RolePrivilege>>((c, ct) => c.Platform.Roles.ListPermissionsAsync(ct), PermissionJson);
		permissions.Should().ContainSingle().Which.Should().BeEquivalentTo(new RolePrivilege
		{
			RolePermissionString = "WAS.SCAN_WAS.READ",
			Domain = "WAS",
			SubDomain = "SCANS",
			Entity = "SCAN_WAS",
			Action = "READ",
			Category = "WEB_APP_SCANNING",
			SubCategory = "SCAN",
			Uuid = "f6a7b8c9-d0e1-2345-f678-90abcdef1234",
			Name = "WasScanWasRead",
			DirectChildren = ["WAS.TOGGLE_WAS.USE"],
			DirectParents = ["WAS.SCAN_WAS.MANAGE"],
			IncludedRolePermissions = ["TIO_BACKEND.ASSET.READ", "WAS.TOGGLE_WAS.USE"],
			IncludingRolePermissions = ["WAS.SCAN_WAS.IMPORT"],
			Equivalents = ["VM.VM_SCAN.VM_SCAN.READ"],
			IsCategoryToggle = false,
			IsSubCategoryToggle = true,
			IsCategoryDefault = false,
			IsSubCategoryDefault = true,
			IsRowSelectable = true
		});
	}

	[Fact]
	public async Task List_GetsAndReadsRoles()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.Roles.ListAsync(ct), $"[{RoleJson}]");
		call.ShouldBe(HttpMethod.Get, "/access-control/v1/roles");

		var roles = await ReadWhenReadOnlyAsync<TenableCloudClient, IReadOnlyList<Role>>((c, ct) => c.Platform.Roles.ListAsync(ct), $"[{RoleJson}]");
		roles.Should().ContainSingle().Which.Should().BeEquivalentTo(ExpectedRole());
	}

	[Fact]
	public async Task Create_PostsRole()
	{
		var request = new RoleCreateRequest
		{
			Name = "Analyst",
			RolePermissionStrings = ["VM.TOGGLE_VM.USE", "VM.VM_SCAN.VM_SCAN.READ"],
			Description = "Analysts",
			Type = "CUSTOM",
			Status = "ENABLED"
		};
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.Roles.CreateAsync(request, ct), RoleJson);
		call.ShouldBe(HttpMethod.Post, "/access-control/v1/roles",
			body: """{"name":"Analyst","role_permission_strings":["VM.TOGGLE_VM.USE","VM.VM_SCAN.VM_SCAN.READ"],"description":"Analysts","type":"CUSTOM","status":"ENABLED"}""");

		var role = await TestClient.ReadAsync<TenableCloudClient, Role>((c, ct) => c.Platform.Roles.CreateAsync(request, ct), RoleJson);
		role.Should().BeEquivalentTo(ExpectedRole());
	}

	[Fact]
	public async Task Get_GetsRole()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.Roles.GetAsync(RoleUuid, ct), RoleJson);
		call.ShouldBe(HttpMethod.Get, $"/access-control/v1/roles/{RoleUuid}");
	}

	[Fact]
	public async Task Update_PutsOnlyTheValuesGiven()
	{
		var request = new RoleUpdateRequest { Description = "Wider access.", RolePermissionStrings = ["VM.TOGGLE_VM.USE"] };
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.Roles.UpdateAsync(RoleUuid, request, ct), RoleJson);
		call.ShouldBe(HttpMethod.Put, $"/access-control/v1/roles/{RoleUuid}", body: """{"role_permission_strings":["VM.TOGGLE_VM.USE"],"description":"Wider access."}""");

		var renamed = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.Roles.UpdateAsync(RoleUuid, new RoleUpdateRequest { Name = "Analysts" }, ct), RoleJson);
		renamed.Body.Should().Be("""{"name":"Analysts"}""");
	}

	[Fact]
	public async Task Delete_DeletesRole()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.Roles.DeleteAsync(RoleUuid, ct), "");
		call.ShouldBe(HttpMethod.Delete, $"/access-control/v1/roles/{RoleUuid}");
	}

	[Fact]
	public async Task Writes_AreRefusedWhenReadOnly()
	{
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>(
			(c, ct) => c.Platform.Roles.CreateAsync(new RoleCreateRequest { Name = "x", RolePermissionStrings = [] }, ct), "POST", "access-control/v1/roles");
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.Platform.Roles.UpdateAsync("r", new RoleUpdateRequest(), ct), "PUT", "access-control/v1/roles/r");
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.Platform.Roles.DeleteAsync("r", ct), "DELETE", "access-control/v1/roles/r");
	}

	[Fact]
	public Task BadRequest_RaisesApiException()
		=> TestClient.ShouldFailAsync<TenableCloudClient>(
			(c, ct) => c.Platform.Roles.CreateAsync(new RoleCreateRequest { Name = "x", RolePermissionStrings = ["WAS.SCAN_WAS.READ"] }, ct),
			HttpStatusCode.BadRequest,
			"""{"error": "Invalid role_permission_string"}""",
			"Invalid role_permission_string");

	private static Role ExpectedRole() => new()
	{
		Name = "Security Analyst",
		Uuid = RoleUuid,
		Description = "Read-only analysts.",
		RolePermissionStrings = ["VM.TOGGLE_VM.USE", "VM.VM_SCAN.VM_SCAN.READ"],
		Type = "CUSTOM",
		Status = "ENABLED",
		ContainerUuid = "c1d2e3f4-a5b6-7890-cdef-123456789abc"
	};
}
