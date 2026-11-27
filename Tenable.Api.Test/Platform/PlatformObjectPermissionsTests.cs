using System.Net;
using Tenable.Api.Platform.Models.AccessControl;

namespace Tenable.Api.Test.Platform;

public class PlatformObjectPermissionsTests
{
	private const string AclJson = """
		{"acls": [{"type": "user", "id": 1, "uuid": "1035e55d-a984-4b1c-acc7-fd2d472126f1", "name": "system", "display_name": "System", "permissions": 128, "owner": 1},
		{"type": "default", "permissions": 16}]}
		""";

	[Fact]
	public async Task Get_GetsByWireTypeAndReadsAcl()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.ObjectPermissions.GetAsync(AclObjectType.ScannerPool, 12, ct), AclJson);
		call.ShouldBe(HttpMethod.Get, "/permissions/scanner-pool/12");

		var acl = await ReadWhenReadOnlyAsync<TenableCloudClient, ObjectAcl>((c, ct) => c.Platform.ObjectPermissions.GetAsync(AclObjectType.AgentGroup, 3, ct), AclJson);
		acl.Acls.Should().BeEquivalentTo(
		[
			new ObjectAclEntry { Type = AclEntryType.User, Id = 1, Uuid = "1035e55d-a984-4b1c-acc7-fd2d472126f1", Name = "system", DisplayName = "System", Permissions = 128, Owner = 1 },
			new ObjectAclEntry { Type = AclEntryType.Default, Permissions = 16 }
		]);
	}

	[Theory]
	[InlineData(AclObjectType.Policy, "policy")]
	[InlineData(AclObjectType.Scan, "scan")]
	[InlineData(AclObjectType.Scanner, "scanner")]
	public async Task Get_SendsEachObjectTypeByWireName(AclObjectType type, string wire)
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.ObjectPermissions.GetAsync(type, 4, ct), AclJson);
		call.ShouldBe(HttpMethod.Get, $"/permissions/{wire}/4");
	}

	[Fact]
	public async Task Update_PutsAcl()
	{
		var request = new ObjectAclRequest
		{
			Acls =
			[
				new ObjectAclGrant { Type = AclEntryType.Default, Permissions = 0 },
				new ObjectAclGrant { Type = AclEntryType.User, Id = 2, Permissions = 64 },
				new ObjectAclGrant { Type = AclEntryType.Group, Id = 3, Permissions = 32 }
			]
		};
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.ObjectPermissions.UpdateAsync(AclObjectType.AgentGroup, 7, request, ct), "");
		call.ShouldBe(HttpMethod.Put, "/permissions/agent-group/7", body: """{"acls":[{"type":"default","permissions":0},{"type":"user","id":2,"permissions":64},{"type":"group","id":3,"permissions":32}]}""");

		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.Platform.ObjectPermissions.UpdateAsync(AclObjectType.Scan, 7, request, ct), "PUT", "permissions/scan/7");
	}

	[Fact]
	public Task NotFound_RaisesApiException()
		=> TestClient.ShouldFailAsync<TenableCloudClient>(
			(c, ct) => c.Platform.ObjectPermissions.GetAsync(AclObjectType.Scan, 99, ct),
			HttpStatusCode.NotFound,
			"""{"error": "Object not found"}""",
			"Object not found");
}
