using System.Net;
using Tenable.Api.Platform.Models.Scanners;
using static Tenable.Api.Test.Support.PlatformScannersTestKit;

namespace Tenable.Api.Test.Platform;

public class PlatformScannerGroupsTests
{
	private const string GroupJson = """
		{"creation_date": 1766250969, "last_modification_date": 1766270593, "owner_id": 1, "owner": "system",
		 "owner_uuid": "09d69c34-4b27-469b-b861-04d57834bc25", "default_permissions": 16, "user_permissions": 128, "shared": 1,
		 "scan_count": 2, "scanner_count": 1, "uuid": "58658822-608a-4a27-abbc-80b557a6f922", "token": "fake-token", "flag": "f",
		 "type": "load_balancing", "name": "Office Group", "network_name": "Default", "id": 102823, "supports_webapp": false,
		 "scanner_id": 144057, "scanner_uuid": "58658822-608a-4a27-abbc-80b557a6f922", "owner_name": "system"}
		""";

	[Fact]
	public async Task List_ReadsGroups()
	{
		var response = $$"""{"scanner_pools": [{{GroupJson}}]}""";
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.ScannerGroups.ListAsync(ct), response);
		call.ShouldBe(HttpMethod.Get, "/scanner-groups");

		var list = await ReadWhenReadOnlyAsync<TenableCloudClient, ScannerGroupList>((c, ct) => c.Platform.ScannerGroups.ListAsync(ct), response);
		list.ScannerPools.Should().ContainSingle().Which.Should().BeEquivalentTo(new ScannerGroup
		{
			CreationDate = Epoch(1766250969),
			LastModificationDate = Epoch(1766270593),
			OwnerId = 1,
			Owner = "system",
			OwnerUuid = "09d69c34-4b27-469b-b861-04d57834bc25",
			DefaultPermissions = 16,
			UserPermissions = 128,
			Shared = 1,
			ScanCount = 2,
			ScannerCount = 1,
			Uuid = "58658822-608a-4a27-abbc-80b557a6f922",
			Token = "fake-token",
			Flag = "f",
			Type = "load_balancing",
			Name = "Office Group",
			NetworkName = "Default",
			Id = 102823,
			SupportsWebapp = false,
			ScannerId = 144057,
			ScannerUuid = "58658822-608a-4a27-abbc-80b557a6f922",
			OwnerName = "system"
		});
	}

	[Fact]
	public async Task Create_PostsGroup()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.ScannerGroups.CreateAsync(new ScannerGroupCreateRequest { Name = "Office Group", Type = "load_balancing" }, ct), GroupJson);
		call.ShouldBe(HttpMethod.Post, "/scanner-groups", body: """{"name":"Office Group","type":"load_balancing"}""");

		var group = await TestClient.ReadAsync<TenableCloudClient, ScannerGroup>((c, ct) => c.Platform.ScannerGroups.CreateAsync(new ScannerGroupCreateRequest { Name = "x" }, ct), GroupJson);
		group.Id.Should().Be(102823);
	}

	[Fact]
	public async Task Get_ReadsGroup()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.ScannerGroups.GetAsync(102823, ct), GroupJson);
		call.ShouldBe(HttpMethod.Get, "/scanner-groups/102823");
	}

	[Fact]
	public async Task Update_PutsNameAndReadsResult()
	{
		const string Response = """
			{"owner_uuid": "09d69c34-4b27-469b-b861-04d57834bc25", "created": 1766250969245, "modified": 1766270593683,
			 "container_uuid": "b9999949-330d-4d83-9a4e-3c6ca7bcbfa2", "uuid": "58658822-608a-4a27-abbc-80b557a6f922", "id": 102823,
			 "name": "New Group Name", "type": "load_balancing", "distributed": false, "default_permissions": 16, "network_name": "Default",
			 "shared": 1, "user_permissions": 128, "supports_webapp": false, "created_in_seconds": 1766250969, "modified_in_seconds": 1766270593}
			""";
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.ScannerGroups.UpdateAsync(102823, new ScannerGroupUpdateRequest { Name = "New Group Name" }, ct), Response);
		call.ShouldBe(HttpMethod.Put, "/scanner-groups/102823", body: """{"name":"New Group Name"}""");

		var result = await TestClient.ReadAsync<TenableCloudClient, ScannerGroupUpdateResult>((c, ct) => c.Platform.ScannerGroups.UpdateAsync(102823, new ScannerGroupUpdateRequest { Name = "x" }, ct), Response);
		result.Should().BeEquivalentTo(new ScannerGroupUpdateResult
		{
			OwnerUuid = "09d69c34-4b27-469b-b861-04d57834bc25",
			Created = 1766250969245,
			Modified = 1766270593683,
			ContainerUuid = "b9999949-330d-4d83-9a4e-3c6ca7bcbfa2",
			Uuid = "58658822-608a-4a27-abbc-80b557a6f922",
			Id = 102823,
			Name = "New Group Name",
			Type = "load_balancing",
			Distributed = false,
			DefaultPermissions = 16,
			NetworkName = "Default",
			Shared = 1,
			UserPermissions = 128,
			SupportsWebapp = false,
			CreatedInSeconds = Epoch(1766250969),
			ModifiedInSeconds = Epoch(1766270593)
		});
	}

	[Fact]
	public async Task Delete_DeletesGroup()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.ScannerGroups.DeleteAsync(102823, ct), "{}");
		call.ShouldBe(HttpMethod.Delete, "/scanner-groups/102823");
	}

	[Fact]
	public async Task ListRoutes_ReadsRoutes()
	{
		const string Response = """[{"route": "example.com"}, {"route": "192.0.2.3"}]""";
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.ScannerGroups.ListRoutesAsync(7, ct), Response);
		call.ShouldBe(HttpMethod.Get, "/scanner-groups/7/routes");

		var routes = await TestClient.ReadAsync<TenableCloudClient, IReadOnlyList<ScanRoute>>((c, ct) => c.Platform.ScannerGroups.ListRoutesAsync(7, ct), Response);
		routes.Select(r => r.Route).Should().Equal("example.com", "192.0.2.3");
	}

	[Fact]
	public async Task UpdateRoutes_PutsRoutes()
	{
		var request = new ScanRoutesRequest { Routes = ["example.com", "*.example.net", "192.0.2.1-192.0.2.255"] };
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.ScannerGroups.UpdateRoutesAsync(7, request, ct), "{}");
		call.ShouldBe(HttpMethod.Put, "/scanner-groups/7/routes", body: """{"routes":["example.com","*.example.net","192.0.2.1-192.0.2.255"]}""");
	}

	[Fact]
	public async Task ListScanners_ReadsScanners()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.ScannerGroups.ListScannersAsync(7, ct), ScannerListJson);
		call.ShouldBe(HttpMethod.Get, "/scanner-groups/7/scanners");

		var list = await TestClient.ReadAsync<TenableCloudClient, ScannerList>((c, ct) => c.Platform.ScannerGroups.ListScannersAsync(7, ct), ScannerListJson);
		list.Scanners.Should().ContainSingle().Which.ShouldBePlatformProductionScanner();
	}

	[Fact]
	public async Task AddAndRemoveScanner_PostAndDelete()
	{
		var add = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.ScannerGroups.AddScannerAsync(7, 5, ct), "{}");
		add.ShouldBe(HttpMethod.Post, "/scanner-groups/7/scanners/5");

		var remove = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.ScannerGroups.RemoveScannerAsync(7, 5, ct), "{}");
		remove.ShouldBe(HttpMethod.Delete, "/scanner-groups/7/scanners/5");
	}

	[Fact]
	public async Task Writes_AreRefusedWhenReadOnly()
	{
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.Platform.ScannerGroups.UpdateAsync(7, new ScannerGroupUpdateRequest { Name = "x" }, ct), "PUT", "scanner-groups/7");
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.Platform.ScannerGroups.DeleteAsync(7, ct), "DELETE", "scanner-groups/7");
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.Platform.ScannerGroups.RemoveScannerAsync(7, 5, ct), "DELETE", "scanner-groups/7/scanners/5");
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.Platform.ScannerGroups.CreateAsync(new ScannerGroupCreateRequest { Name = "x" }, ct), "POST", "scanner-groups");
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.Platform.ScannerGroups.AddScannerAsync(7, 5, ct), "POST", "scanner-groups/7/scanners/5");
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.Platform.ScannerGroups.UpdateRoutesAsync(7, new ScanRoutesRequest { Routes = [] }, ct), "PUT", "scanner-groups/7/routes");
	}

	[Fact]
	public Task Conflict_RaisesApiException()
		=> TestClient.ShouldFailAsync<TenableCloudClient>(
			(c, ct) => c.Platform.ScannerGroups.DeleteAsync(7, ct),
			HttpStatusCode.Conflict,
			"""{"error": "Scanner group is in use"}""",
			"Scanner group is in use");
}
