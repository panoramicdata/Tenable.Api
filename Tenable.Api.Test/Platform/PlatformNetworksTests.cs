using System.Net;
using Tenable.Api.Platform.Models.Networks;
using Tenable.Api.Platform.Models.Paging;
using Tenable.Api.Platform.Models.Scanners;
using static Tenable.Api.Test.Support.PlatformScannersTestKit;

namespace Tenable.Api.Test.Platform;

public class PlatformNetworksTests
{
	private const string NetworkId = "42475f11-5e6b-4d6a-a53d-63fe494961df";

	private const string NetworkJson = """
		{"owner_uuid": "0e67b283-07a4-464c-a5e4-7b42576962fd", "created": 1778451602865, "modified": 1778451602866, "scanner_count": 2,
		 "uuid": "42475f11-5e6b-4d6a-a53d-63fe494961df", "name": "Headquarters", "description": "Office devices", "is_default": false,
		 "created_by": "0f403df2-3b35-4339-9f74-1574805de203", "modified_by": "0f403df2-3b35-4339-9f74-1574805de204",
		 "deleted": 1778451602999, "deleted_by": "0f403df2-3b35-4339-9f74-1574805de205", "assets_ttl_days": 91,
		 "created_in_seconds": 1778451602, "modified_in_seconds": 1778451603}
		""";

	[Fact]
	public async Task List_SendsOptionsAndReadsNetworks()
	{
		var response = $$"""{"networks": [{{NetworkJson}}], "pagination": {"total": 2, "limit": 50, "offset": 0, "sort": [{"name": "name", "order": "asc"}]} }""";
		var options = new NetworkListOptions { Filters = ["name:match:office", "name:match:hq"], FilterType = "and", Limit = 50, Offset = 10, Sort = "name:asc", IncludeDeleted = true };
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.Networks.ListAsync(options, ct), response);
		call.ShouldBe(HttpMethod.Get, "/networks", "?includeDeleted=true&f=name%3Amatch%3Aoffice&f=name%3Amatch%3Ahq&ft=and&limit=50&offset=10&sort=name%3Aasc");

		var list = await ReadWhenReadOnlyAsync<TenableCloudClient, NetworkList>((c, ct) => c.Platform.Networks.ListAsync(null, ct), response);
		list.Pagination.Should().BeEquivalentTo(new ListPagination { Total = 2, Limit = 50, Offset = 0, Sort = [new ListSort { Name = "name", Order = "asc" }] });
		list.Networks.Should().ContainSingle().Which.Should().BeEquivalentTo(new Network
		{
			OwnerUuid = "0e67b283-07a4-464c-a5e4-7b42576962fd",
			Created = 1778451602865,
			Modified = 1778451602866,
			ScannerCount = 2,
			Uuid = NetworkId,
			Name = "Headquarters",
			Description = "Office devices",
			IsDefault = false,
			CreatedBy = "0f403df2-3b35-4339-9f74-1574805de203",
			ModifiedBy = "0f403df2-3b35-4339-9f74-1574805de204",
			Deleted = 1778451602999,
			DeletedBy = "0f403df2-3b35-4339-9f74-1574805de205",
			AssetsTtlDays = 91,
			CreatedInSeconds = Epoch(1778451602),
			ModifiedInSeconds = Epoch(1778451603)
		});
	}

	[Fact]
	public async Task List_WithoutOptions_SendsNoQuery()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.Networks.ListAsync(null, ct), "{}");
		call.ShouldBe(HttpMethod.Get, "/networks");
	}

	[Fact]
	public async Task CreateAndUpdate_SendNetwork()
	{
		var request = new NetworkRequest { Name = "Headquarters", Description = "Office devices", AssetsTtlDays = 91 };
		const string Body = """{"name":"Headquarters","description":"Office devices","assets_ttl_days":91}""";
		var create = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.Networks.CreateAsync(request, ct), NetworkJson);
		create.ShouldBe(HttpMethod.Post, "/networks", body: Body);

		var update = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.Networks.UpdateAsync(NetworkId, request, ct), NetworkJson);
		update.ShouldBe(HttpMethod.Put, "/networks/" + NetworkId, body: Body);

		var network = await TestClient.ReadAsync<TenableCloudClient, Network>((c, ct) => c.Platform.Networks.UpdateAsync(NetworkId, request, ct), NetworkJson);
		network.Name.Should().Be("Headquarters");
	}

	[Fact]
	public async Task GetAndDelete_AddressNetwork()
	{
		var get = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.Networks.GetAsync(NetworkId, ct), NetworkJson);
		get.ShouldBe(HttpMethod.Get, "/networks/" + NetworkId);

		var delete = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.Networks.DeleteAsync(NetworkId, ct), "{}");
		delete.ShouldBe(HttpMethod.Delete, "/networks/" + NetworkId);
	}

	[Fact]
	public async Task CountAssetsNotSeen_ReadsCounts()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.Networks.CountAssetsNotSeenAsync(NetworkId, 30, ct), "{}");
		call.ShouldBe(HttpMethod.Get, "/networks/" + NetworkId + "/counts/assets-not-seen-in/30");

		var counts = await TestClient.ReadAsync<TenableCloudClient, NetworkAssetCount>((c, ct) => c.Platform.Networks.CountAssetsNotSeenAsync(NetworkId, 30, ct), """{"numAssetsNotSeen": 200, "numAssetsTotal": 1000}""");
		counts.Should().BeEquivalentTo(new NetworkAssetCount { NumAssetsNotSeen = 200, NumAssetsTotal = 1000 });

		var misspelt = await TestClient.ReadAsync<TenableCloudClient, NetworkAssetCount>((c, ct) => c.Platform.Networks.CountAssetsNotSeenAsync(NetworkId, 30, ct), """{"numAssetstotal": 7}""");
		misspelt.NumAssetsTotal.Should().Be(7, "the definition also spells the total numAssetstotal");
	}

	[Fact]
	public async Task ListScanners_ReadsScanners()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.Networks.ListScannersAsync(NetworkId, ct), ScannerListJson);
		call.ShouldBe(HttpMethod.Get, "/networks/" + NetworkId + "/scanners");

		var assignable = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.Networks.ListAssignableScannersAsync(NetworkId, ct), ScannerListJson);
		assignable.ShouldBe(HttpMethod.Get, "/networks/" + NetworkId + "/assignable-scanners");

		var list = await TestClient.ReadAsync<TenableCloudClient, ScannerList>((c, ct) => c.Platform.Networks.ListAssignableScannersAsync(NetworkId, ct), ScannerListJson);
		list.Scanners.Should().ContainSingle().Which.ShouldBePlatformProductionScanner();
	}

	[Fact]
	public async Task AssignScanners_PostToNetwork()
	{
		var bulk = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.Networks.AssignScannersAsync(NetworkId, new NetworkScannersRequest { ScannerUuids = ["s1", "s2"] }, ct), "{}");
		bulk.ShouldBe(HttpMethod.Post, "/networks/" + NetworkId + "/scanners", body: """{"scanner_uuids":["s1","s2"]}""");

		var one = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.Networks.AssignScannerAsync(NetworkId, "s1", ct), "{}");
		one.ShouldBe(HttpMethod.Post, "/networks/" + NetworkId + "/scanners/s1");
	}

	[Fact]
	public async Task Writes_AreRefusedWhenReadOnly()
	{
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.Platform.Networks.AssignScannersAsync(NetworkId, new NetworkScannersRequest { ScannerUuids = [] }, ct), "POST", "networks/" + NetworkId + "/scanners");
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.Platform.Networks.UpdateAsync(NetworkId, new NetworkRequest { Name = "x" }, ct), "PUT", "networks/" + NetworkId);
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.Platform.Networks.CreateAsync(new NetworkRequest { Name = "x" }, ct), "POST", "networks");
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.Platform.Networks.DeleteAsync(NetworkId, ct), "DELETE", "networks/" + NetworkId);
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.Platform.Networks.AssignScannerAsync(NetworkId, "s1", ct), "POST", "networks/" + NetworkId + "/scanners/s1");
	}

	[Fact]
	public Task BadRequest_RaisesApiException()
		=> TestClient.ShouldFailAsync<TenableCloudClient>(
			(c, ct) => c.Platform.Networks.CreateAsync(new NetworkRequest { Name = "Default" }, ct),
			HttpStatusCode.BadRequest,
			"""{"error": "Invalid name"}""",
			"Invalid name");
}
