using System.Net;
using Tenable.Api.ExposureManagement.Models;
using static Tenable.Api.Test.Support.RecordedCallAssertions;

namespace Tenable.Api.Test.ExposureManagement;

public class ExposureInventoryTests
{
	internal const string PropertiesJson = """
		{"data": [{"key": "asset_class", "readable_name": "Asset Class", "description": "The class of the asset", "operators": ["=", "!="],
		"sortable": true, "filterable": false, "control": {"type": "STRING", "multiple_allowed": true,
		"selection": [{"name": "Device", "value": "DEVICE", "deprecated": false, "third_party": true}], "regex": {"hint": "DEVICE", "expression": "^[A-Z]+$"}}}]}
		""";

	internal static readonly InventoryPropertyList ExpectedProperties = new()
	{
		Data =
		[
			new InventoryProperty
			{
				Key = "asset_class",
				ReadableName = "Asset Class",
				Description = "The class of the asset",
				Operators = ["=", "!="],
				Sortable = true,
				Filterable = false,
				Control = new InventoryPropertyControl
				{
					Type = "STRING",
					MultipleAllowed = true,
					Selection = [new InventoryPropertyValue { Name = "Device", Value = "DEVICE", Deprecated = false, ThirdParty = true }],
					Regex = new InventoryPropertyRegex { Hint = "DEVICE", Expression = "^[A-Z]+$" }
				}
			}
		]
	};

	internal const string PaginationJson = """{"total": 1, "offset": 0, "limit": 10, "sort": {"name": "aes", "order": "desc"}}""";

	internal static readonly ExposurePagination ExpectedPagination = new() { Total = 1, Offset = 0, Limit = 10, Sort = new ExposureSort { Name = "aes", Order = "desc" } };

	internal const string SearchJson = """{"query":{"mode":"simple","text":"host"},"filters":[{"property":"asset_class","operator":"contains","value":["DEVICE","ACCOUNT"]}]}""";

	internal static InventorySearchRequest Search() => new()
	{
		Query = new InventoryQuery { Mode = "simple", Text = "host" },
		Filters = [new InventoryFilter { Property = "asset_class", Operator = "contains", Value = ["DEVICE", "ACCOUNT"] }]
	};

	private static readonly InventorySearchOptions Paging = new() { ExtraProperties = "ipv4_addresses,os", Offset = 10, Limit = 10, Sort = "aes:desc" };

	private const string PagingQuery = "?extra_properties=ipv4_addresses%2Cos&offset=10&limit=10&sort=aes%3Adesc";

	[Fact]
	public async Task ListAssetProperties_SendsAssetClassesAndReadsProperties()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>(
			(c, ct) => c.ExposureManagement.Inventory.ListAssetPropertiesAsync(new AssetPropertyOptions { AssetClasses = ["DEVICE", "ACCOUNT"] }, ct),
			"{}");
		call.ShouldBe(HttpMethod.Get, "/api/v1/t1/inventory/assets/properties", "?asset_classes=DEVICE&asset_classes=ACCOUNT");

		var properties = await TestClient.ReadAsync<TenableCloudClient, InventoryPropertyList>((c, ct) => c.ExposureManagement.Inventory.ListAssetPropertiesAsync(null, ct), PropertiesJson);
		properties.Should().BeEquivalentTo(ExpectedProperties);
	}

	[Fact]
	public async Task ListFindingProperties_ReadsProperties()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.ExposureManagement.Inventory.ListFindingPropertiesAsync(ct), "{}");
		call.ShouldBe(HttpMethod.Get, "/api/v1/t1/inventory/findings/properties");

		var properties = await TestClient.ReadAsync<TenableCloudClient, InventoryPropertyList>((c, ct) => c.ExposureManagement.Inventory.ListFindingPropertiesAsync(ct), PropertiesJson);
		properties.Should().BeEquivalentTo(ExpectedProperties);
	}

	[Fact]
	public async Task ListSoftwareProperties_ReadsProperties()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.ExposureManagement.Inventory.ListSoftwarePropertiesAsync(ct), "{}");
		call.ShouldBe(HttpMethod.Get, "/api/v1/t1/inventory/software/properties");
	}

	[Fact]
	public async Task SearchAssets_PostsQueryAndIsAllowedWhenReadOnly()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.ExposureManagement.Inventory.SearchAssetsAsync(Paging, Search(), ct), "{}");
		call.ShouldBe(HttpMethod.Post, "/api/v1/t1/inventory/assets/search", PagingQuery, SearchJson);

		const string json = $$$"""
			{"data": [{"id": "309f87d2-9234-54a7-973f-0526600b4e91", "asset_class": "DEVICE", "name": "host01", "aes": 812, "acr": 7,
			"extra_properties": {"ipv4_addresses": ["192.0.2.20"]}}], "pagination": {{{PaginationJson}}} }
			""";
		var result = await ReadWhenReadOnlyAsync<TenableCloudClient, AssetSearchResult>((c, ct) => c.ExposureManagement.Inventory.SearchAssetsAsync(null, Search(), ct), json);
		result.Pagination.Should().BeEquivalentTo(ExpectedPagination);
		result.Data.Should().ContainSingle().Which.Should().BeEquivalentTo(
			new InventoryAsset { Id = "309f87d2-9234-54a7-973f-0526600b4e91", AssetClass = "DEVICE", Name = "host01", Aes = 812, Acr = 7 },
			o => o.Excluding(a => a.ExtraProperties));
		result.Data[0].ExtraProperties!.Value.GetProperty("ipv4_addresses")[0].GetString().Should().Be("192.0.2.20");
	}

	[Fact]
	public async Task SearchFindings_PostsQueryAndIsAllowedWhenReadOnly()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.ExposureManagement.Inventory.SearchFindingsAsync(Paging, Search(), ct), "{}");
		call.ShouldBe(HttpMethod.Post, "/api/v1/t1/inventory/findings/search", PagingQuery, SearchJson);

		const string json = """
			{"data": [{"id": "0040b719-9b8a-4fbc-b4ce-15461d2f831b", "name": "KB4497932: Security update", "asset_id": "a1", "state": "ACTIVE",
			"severity": "HIGH", "extra_properties": {"cve": ["CVE-2019-0001"]}}]}
			""";
		var result = await ReadWhenReadOnlyAsync<TenableCloudClient, FindingSearchResult>((c, ct) => c.ExposureManagement.Inventory.SearchFindingsAsync(null, Search(), ct), json);
		result.Pagination.Should().BeNull();
		result.Data.Should().ContainSingle().Which.Should().BeEquivalentTo(
			new InventoryFinding { Id = "0040b719-9b8a-4fbc-b4ce-15461d2f831b", Name = "KB4497932: Security update", AssetId = "a1", State = "ACTIVE", Severity = "HIGH" },
			o => o.Excluding(f => f.ExtraProperties));
		result.Data[0].ExtraProperties!.Value.GetProperty("cve")[0].GetString().Should().Be("CVE-2019-0001");
	}

	[Fact]
	public async Task SearchSoftware_PostsQueryAndIsAllowedWhenReadOnly()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.ExposureManagement.Inventory.SearchSoftwareAsync(null, new InventorySearchRequest(), ct), "{}");
		call.ShouldBe(HttpMethod.Post, "/api/v1/t1/inventory/software/search", body: "{}");

		const string json = """{"data": [{"application": ".net_core", "publisher": "microsoft", "type": ["APPLICATION"], "devices_count": 3, "extra_properties": {}}]}""";
		var result = await ReadWhenReadOnlyAsync<TenableCloudClient, SoftwareSearchResult>((c, ct) => c.ExposureManagement.Inventory.SearchSoftwareAsync(null, Search(), ct), json);
		result.Data.Should().ContainSingle().Which.Should().BeEquivalentTo(
			new InventorySoftware { Application = ".net_core", Publisher = "microsoft", Types = ["APPLICATION"], DevicesCount = 3 },
			o => o.Excluding(s => s.ExtraProperties));
	}

	[Fact]
	public Task BadRequest_RaisesApiException()
		=> TestClient.ShouldFailAsync<TenableCloudClient>(
			(c, ct) => c.ExposureManagement.Inventory.SearchFindingsAsync(null, Search(), ct),
			HttpStatusCode.BadRequest,
			"""{"message": "Only the simple query mode is supported"}""",
			"Only the simple query mode is supported");
}
