using System.Net;
using Tenable.Api.Asm.Models;
using static Tenable.Api.Test.Support.AsmAssetsTestKit;
using static Tenable.Api.Test.Support.RecordedCallAssertions;

namespace Tenable.Api.Test.Asm;

public class AsmInventoriesTests
{
	private const string InventoryJson = """
		{"inventory_id": 2, "inventory_name": "Main", "description": "All assets", "notes": "n", "current_asset_count": 120,
		"source_suggestions": 1, "suggestions_count": 4, "business_id": 1, "api_key": "fake-inventory-key", "enumeration_wordlist": "custom",
		"has_custom_wordlist": true, "users_total": 3, "app_refresh_rate_days": 7, "ext_container_id": "c-1",
		"html_custom_column_enabled": false, "is_default": true}
		""";

	private const string SettingsJson = """{"name": "Main", "description": "All assets", "source_suggestions": 1, "enumeration_wordlist": "custom"}""";

	[Fact]
	public async Task List_ReadsInventories()
	{
		const string Response = $$"""{"list": [{{InventoryJson}}], "total": 1, "actualInventory": {{InventoryJson}}, "unseen_suggestions": 2, "default_inventory_id": 2}""";
		var options = new InventoryListOptions { Offset = 0, Limit = 10, Search = "Ma in", SortBy = "inventory_name", SortAscending = true, IncludeSuggestionCount = true };
		var call = await TestClient.CaptureAsync<TenableAsmClient>((c, ct) => c.Inventories.ListAsync(options, ct), Response);
		call.ShouldBe(HttpMethod.Get, "/api/1.0/inventories/list", "?limit=10&search=Ma%20in&include_suggestion_count=true&offset=0&sortby=inventory_name&sortorder=true");

		var list = await ReadWhenReadOnlyAsync<TenableAsmClient, InventoryList>((c, ct) => c.Inventories.ListAsync(null, ct), Response);
		list.Total.Should().Be(1);
		list.UnseenSuggestions.Should().Be(2);
		list.DefaultInventoryId.Should().Be(2);
		list.CurrentInventory.Should().BeEquivalentTo(ExpectedInventory());
		list.Inventories.Should().ContainSingle().Which.Should().BeEquivalentTo(ExpectedInventory());
	}

	[Fact]
	public async Task Create_SendsQuery()
	{
		const string Response = """{"inventory_id": 9, "inventory_name": "New one", "api_key": "fake-new-key"}""";
		var call = await TestClient.CaptureAsync<TenableAsmClient>((c, ct) => c.Inventories.CreateAsync("New one", 2, ct), Response);
		call.ShouldBe(HttpMethod.Post, "/api/1.0/inventories/create", "?inventory_name=New%20one&template_inventory_id=2");

		var bare = await TestClient.CaptureAsync<TenableAsmClient>((c, ct) => c.Inventories.CreateAsync("Solo", null, ct), Response);
		bare.ShouldBe(HttpMethod.Post, "/api/1.0/inventories/create", "?inventory_name=Solo");

		var created = await TestClient.ReadAsync<TenableAsmClient, Inventory>((c, ct) => c.Inventories.CreateAsync("New one", null, ct), Response);
		created.Should().BeEquivalentTo(new Inventory { Id = 9, Name = "New one", ApiKey = "fake-new-key" });
	}

	[Fact]
	public async Task Leave_SendsInventoryId()
	{
		var call = await TestClient.CaptureAsync<TenableAsmClient>((c, ct) => c.Inventories.LeaveAsync(9, ct), """{"numberOfRowsDeleted": 1}""");
		call.ShouldBe(HttpMethod.Post, "/api/1.0/inventories/delete", "?inventory_id=9");
	}

	[Fact]
	public async Task ListAssets_PostsFiltersAndReadsPage()
	{
		const string Response = $$"""{"total": 120, "hiddenCount": 3, "stats": {"total": 120}, {{PageFieldsJson}}}""";
		var call = await TestClient.CaptureAsync<TenableAsmClient>((c, ct) => c.Inventories.ListAssetsAsync(50, PageOptions(), Filters(), ct), Response);
		call.ShouldBe(HttpMethod.Post, "/api/1.0/inventory", PageQuery, body: FiltersJson);

		var page = await ReadWhenReadOnlyAsync<TenableAsmClient, InventoryAssetPage>((c, ct) => c.Inventories.ListAssetsAsync(50, null, [], ct), Response);
		page.ShouldMatchPageFields();
		page.Total.Should().Be(120);
		page.HiddenCount.Should().Be(3);
		page.Stats!.Total.Should().Be(120);
	}

	[Fact]
	public async Task UpdateCurrent_PatchesSettings()
	{
		var settings = new InventorySettings { Name = "Main", Description = "All assets", SourceSuggestions = 1, EnumerationWordlist = "custom" };
		var call = await TestClient.CaptureAsync<TenableAsmClient>((c, ct) => c.Inventories.UpdateCurrentAsync(settings, ct), SettingsJson);
		call.ShouldBe(HttpMethod.Patch, "/api/1.0/inventory/current", body: """{"name":"Main","description":"All assets","source_suggestions":1,"enumeration_wordlist":"custom"}""");

		var result = await TestClient.ReadAsync<TenableAsmClient, InventorySettings>((c, ct) => c.Inventories.UpdateCurrentAsync(new InventorySettings { Name = "Main" }, ct), SettingsJson);
		result.Should().BeEquivalentTo(settings);
	}

	[Fact]
	public async Task GetAssetLimit_ReadsLimit()
	{
		const string Response = """{"asset_limit": 10000, "limit_reached": false}""";
		var call = await TestClient.CaptureAsync<TenableAsmClient>((c, ct) => c.Inventories.GetAssetLimitAsync(ct), Response);
		call.ShouldBe(HttpMethod.Get, "/api/1.0/inventory/limit");

		var limit = await ReadWhenReadOnlyAsync<TenableAsmClient, AssetLimit>((c, ct) => c.Inventories.GetAssetLimitAsync(ct), Response);
		limit.Should().BeEquivalentTo(new AssetLimit { Limit = 10000, LimitReached = false });
	}

	[Fact]
	public async Task Writes_AreRefusedWhenReadOnly()
	{
		await ShouldBeRefusedWhenReadOnlyAsync<TenableAsmClient>((c, ct) => c.Inventories.CreateAsync("x", null, ct), "POST", "inventories/create");
		await ShouldBeRefusedWhenReadOnlyAsync<TenableAsmClient>((c, ct) => c.Inventories.LeaveAsync(9, ct), "POST", "inventories/delete");
		await ShouldBeRefusedWhenReadOnlyAsync<TenableAsmClient>((c, ct) => c.Inventories.UpdateCurrentAsync(new InventorySettings(), ct), "PATCH", "inventory/current");
	}

	[Fact]
	public Task Unauthorized_RaisesApiException()
		=> TestClient.ShouldFailAsync<TenableAsmClient>(
			(c, ct) => c.Inventories.GetAssetLimitAsync(ct),
			HttpStatusCode.Unauthorized,
			"""{"code": "UNAUTHORIZED", "message": "Invalid API key"}""",
			"Invalid API key");

	private static Inventory ExpectedInventory() => new()
	{
		Id = 2,
		Name = "Main",
		Description = "All assets",
		Notes = "n",
		CurrentAssetCount = 120,
		SourceSuggestions = 1,
		SuggestionsCount = 4,
		BusinessId = 1,
		ApiKey = "fake-inventory-key",
		EnumerationWordlist = "custom",
		HasCustomWordlist = true,
		UsersTotal = 3,
		AppRefreshRateDays = 7,
		ExternalContainerId = "c-1",
		HtmlCustomColumnEnabled = false,
		IsDefault = true
	};
}
