using System.Net;
using Tenable.Api.Asm.Models;
using static Tenable.Api.Test.Support.AsmAssetsTestKit;
using static Tenable.Api.Test.Support.RecordedCallAssertions;

namespace Tenable.Api.Test.Asm;

public class AsmAssetsTests
{
	private const string StatusJson = """{"status": "ok"}""";

	[Fact]
	public async Task Get_ReadsAsset()
	{
		var call = await TestClient.CaptureAsync<TenableAsmClient>((c, ct) => c.Assets.GetAsync("a/1", ct), AssetJson);
		call.ShouldBe(HttpMethod.Get, "/api/1.0/asset/a%2F1");

		var sample = await ReadWhenReadOnlyAsync<TenableAsmClient, Asset>((c, ct) => c.Assets.GetAsync("a1", ct), AssetJson);
		sample.ShouldMatchSampleAsset();

		var (json, expected) = EveryColumn();
		var asset = await TestClient.ReadAsync<TenableAsmClient, Asset>((c, ct) => c.Assets.GetAsync("a1", ct), json);
		asset.ShouldHoldEveryColumn(expected);
		asset.AdditionalProperties.Should().BeNull("every column in the response is modelled");
	}

	[Fact]
	public async Task GetHistory_ReadsEvents()
	{
		const string Response = """{"events": [{"date": "2026-11-01T10:00:00Z", "event": "Port 443 opened"}]}""";
		var call = await TestClient.CaptureAsync<TenableAsmClient>((c, ct) => c.Assets.GetHistoryAsync("a1", ct), Response);
		call.ShouldBe(HttpMethod.Get, "/api/1.0/asset/a1/history");

		var history = await TestClient.ReadAsync<TenableAsmClient, AssetHistory>((c, ct) => c.Assets.GetHistoryAsync("a1", ct), Response);
		history.Events.Should().ContainSingle().Which.Should().BeEquivalentTo(new AssetEvent { Date = new DateTimeOffset(2026, 11, 1, 10, 0, 0, TimeSpan.Zero), Event = "Port 443 opened" });
	}

	[Fact]
	public async Task GetSeverityBreakdown_ReadsCriteria()
	{
		const string Response = """{"severity_ranking": "critical", "severity_breakdown": {"criteria-name": "Criteria description."}, "highest_cve": {"cve": "CVE-2019-10072", "cvss3_score": 7.5}}""";
		var call = await TestClient.CaptureAsync<TenableAsmClient>((c, ct) => c.Assets.GetSeverityBreakdownAsync("a1", ct), Response);
		call.ShouldBe(HttpMethod.Get, "/api/1.0/asset/a1/severity-breakdown");

		var breakdown = await TestClient.ReadAsync<TenableAsmClient, AssetSeverityBreakdown>((c, ct) => c.Assets.GetSeverityBreakdownAsync("a1", ct), Response);
		breakdown.SeverityRanking.Should().Be(AsmSeverityRanking.Critical);
		breakdown.Criteria.Should().Equal(new Dictionary<string, string> { ["criteria-name"] = "Criteria description." });
		breakdown.HighestCve.Should().BeEquivalentTo(new AssetCve { Cve = "CVE-2019-10072", Cvss3Score = 7.5 });

		var empty = await TestClient.ReadAsync<TenableAsmClient, AssetSeverityBreakdown>((c, ct) => c.Assets.GetSeverityBreakdownAsync("a1", ct), """{"severity_ranking": "none"}""");
		empty.Criteria.Should().BeEmpty();
		empty.HighestCve.Should().BeNull();
	}

	[Fact]
	public async Task List_PostsIdsAndIsAllowedWhenReadOnly()
	{
		var call = await TestClient.CaptureAsync<TenableAsmClient>((c, ct) => c.Assets.ListAsync(["a1", "a2"], "id,bd.ip_address", ct), $"[{AssetJson}]");
		call.ShouldBe(HttpMethod.Post, "/api/1.0/assets", "?columns=id%2Cbd.ip_address", body: """["a1","a2"]""");

		var all = await TestClient.CaptureAsync<TenableAsmClient>((c, ct) => c.Assets.ListAsync(["a1"], null, ct), "[]");
		all.ShouldBe(HttpMethod.Post, "/api/1.0/assets", body: """["a1"]""");

		var assets = await ReadWhenReadOnlyAsync<TenableAsmClient, IReadOnlyList<Asset>>((c, ct) => c.Assets.ListAsync(["a1"], null, ct), $"[{AssetJson}]");
		assets.Should().ContainSingle().Which.ShouldMatchSampleAsset();
	}

	[Fact]
	public async Task ListArchived_PostsFiltersWithPaging()
	{
		const string Response = $$"""{"total": 7, "limit": 50, "offset": 100, {{PageFieldsJson}}}""";
		var call = await TestClient.CaptureAsync<TenableAsmClient>((c, ct) => c.Assets.ListArchivedAsync(50, PageOptions(), Filters(), ct), Response);
		call.ShouldBe(HttpMethod.Post, "/api/1.0/hiddenassets", PageQuery, body: FiltersJson);

		var page = await ReadWhenReadOnlyAsync<TenableAsmClient, ArchivedAssetPage>((c, ct) => c.Assets.ListArchivedAsync(50, null, [], ct), Response);
		page.ShouldMatchPageFields();
		page.Total.Should().Be(7);
		page.Limit.Should().Be(50);
		page.Offset.Should().Be(100);

		var bare = await TestClient.CaptureAsync<TenableAsmClient>((c, ct) => c.Assets.ListArchivedAsync(10, null, [], ct), Response);
		bare.ShouldBe(HttpMethod.Post, "/api/1.0/hiddenassets", "?limit=10", body: "[]");
	}

	[Fact]
	public async Task Move_PostsIds()
	{
		var request = new AssetMoveRequest { TargetInventoryId = 3, AssetIds = ["a1", "a2"], CopyInstead = true };
		var call = await TestClient.CaptureAsync<TenableAsmClient>((c, ct) => c.Assets.MoveAsync(request, ct), StatusJson);
		call.ShouldBe(HttpMethod.Post, "/api/1.0/asset/bulkmove", body: """{"asset_ids":["a1","a2"],"target_inventory_id":3,"copy_instead":true}""");

		var result = await TestClient.ReadAsync<TenableAsmClient, StatusResult>((c, ct) => c.Assets.MoveAsync(request, ct), StatusJson);
		result.Status.Should().Be("ok");
	}

	[Fact]
	public async Task MoveFiltered_PostsFilters()
	{
		var request = new AssetFilterMoveRequest { TargetInventoryId = 3, Filters = Filters() };
		var call = await TestClient.CaptureAsync<TenableAsmClient>((c, ct) => c.Assets.MoveFilteredAsync(request, ct), StatusJson);
		call.ShouldBe(HttpMethod.Post, "/api/1.0/asset/bulkmovefilter", body: $$"""{"filters":{{FiltersJson}},"target_inventory_id":3}""");
	}

	[Fact]
	public async Task Archive_PostsChanges()
	{
		AssetArchiveChange[] changes = [new() { Id = "a1", Archive = true }, new() { Id = "a2", Archive = false }];
		var call = await TestClient.CaptureAsync<TenableAsmClient>((c, ct) => c.Assets.ArchiveAsync(changes, ct), StatusJson);
		call.ShouldBe(HttpMethod.Post, "/api/1.0/asset/hide", body: """[{"id":"a1","hidden":true},{"id":"a2","hidden":false}]""");
	}

	[Fact]
	public async Task ArchiveFiltered_PostsFilters()
	{
		var call = await TestClient.CaptureAsync<TenableAsmClient>((c, ct) => c.Assets.ArchiveFilteredAsync(Filters(), ct), StatusJson);
		call.ShouldBe(HttpMethod.Post, "/api/1.0/asset/hidefilter", body: FiltersJson);
	}

	[Fact]
	public async Task Writes_AreRefusedWhenReadOnly()
	{
		await ShouldBeRefusedWhenReadOnlyAsync<TenableAsmClient>((c, ct) => c.Assets.MoveAsync(new AssetMoveRequest { TargetInventoryId = 3, AssetIds = ["a1"] }, ct), "POST", "asset/bulkmove");
		await ShouldBeRefusedWhenReadOnlyAsync<TenableAsmClient>((c, ct) => c.Assets.MoveFilteredAsync(new AssetFilterMoveRequest { TargetInventoryId = 3, Filters = [] }, ct), "POST", "asset/bulkmovefilter");
		await ShouldBeRefusedWhenReadOnlyAsync<TenableAsmClient>((c, ct) => c.Assets.ArchiveAsync([], ct), "POST", "asset/hide");
		await ShouldBeRefusedWhenReadOnlyAsync<TenableAsmClient>((c, ct) => c.Assets.ArchiveFilteredAsync([], ct), "POST", "asset/hidefilter");
	}

	[Fact]
	public Task NotFound_RaisesApiExceptionWithAsmMessage()
		=> TestClient.ShouldFailAsync<TenableAsmClient>(
			(c, ct) => c.Assets.GetAsync("missing", ct),
			HttpStatusCode.NotFound,
			"""{"code": "NOT_FOUND", "message": "Asset not found"}""",
			"Asset not found");
}
