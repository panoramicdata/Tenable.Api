using System.Net;
using Tenable.Api.Asm.Models;
using static Tenable.Api.Test.Support.AsmAssetsTestKit;
using static Tenable.Api.Test.Support.RecordedCallAssertions;

namespace Tenable.Api.Test.Asm;

public partial class AsmSourcesTests
{
	private const string SourceJson = """
		{"id": 21, "keyword": "example.com", "search_type": "domain", "searchparams": "p", "dbdate": 20261101, "results_count": 40,
		"results_fetched": 38, "company_id": 2, "created_at": "2026-11-01T10:00:00Z", "updated_at": "2026-11-02T10:00:00Z",
		"deleted_at": "2026-11-03T10:00:00Z", "screenshot": "https://example.com/s.png", "limited_result": 0, "txt_records_fetched": 3, "is_elastic": true}
		""";

	private const string AddedJson = """{"id": 21, "keyword": "example.com", "results_count": 0, "results_fetched": 0, "dbdate": 20261101}""";

	[Fact]
	public async Task List_ReadsSources()
	{
		const string Response = $$"""{"searches": [{{SourceJson}}], "total": 1}""";
		var options = new SourceListOptions { Offset = 20, SortBy = "abc", Search = "exam" };
		var call = await TestClient.CaptureAsync<TenableAsmClient>((c, ct) => c.Sources.ListAsync(10, options, ct), Response);
		call.ShouldBe(HttpMethod.Get, "/api/1.0/sources", "?limit=10&offset=20&sortby=abc&search=exam");

		var list = await ReadWhenReadOnlyAsync<TenableAsmClient, SourceList>((c, ct) => c.Sources.ListAsync(10, null, ct), Response);
		list.Total.Should().Be(1);
		list.Sources.Should().ContainSingle().Which.Should().BeEquivalentTo(new Source
		{
			Id = 21,
			Keyword = "example.com",
			SearchType = "domain",
			SearchParams = "p",
			DbDate = 20261101,
			ResultsCount = 40,
			ResultsFetched = 38,
			InventoryId = 2,
			CreatedAt = new DateTimeOffset(2026, 11, 1, 10, 0, 0, TimeSpan.Zero),
			UpdatedAt = new DateTimeOffset(2026, 11, 2, 10, 0, 0, TimeSpan.Zero),
			DeletedAt = new DateTimeOffset(2026, 11, 3, 10, 0, 0, TimeSpan.Zero),
			ScreenshotUrl = "https://example.com/s.png",
			LimitedResult = false,
			TxtRecordsFetched = 3,
			IsElastic = true
		});
	}

	[Fact]
	public async Task Get_PostsFiltersAndReadsPage()
	{
		const string Response = $$"""
			{"id": 21, "keyword": "example.com", "search_type": "domain", "results_count": 40, "results_fetched": 38, "searchparams": "p",
			"dbdate": 20261101, "is_elastic": false, "total": 40, "hiddenCount": 2, {{PageFieldsJson}}}
			""";
		var call = await TestClient.CaptureAsync<TenableAsmClient>((c, ct) => c.Sources.GetAsync(21, 50, PageOptions(), Filters(), ct), Response);
		call.ShouldBe(HttpMethod.Post, "/api/1.0/source/21", PageQuery, body: FiltersJson);

		var page = await ReadWhenReadOnlyAsync<TenableAsmClient, SourceAssetPage>((c, ct) => c.Sources.GetAsync(21, 50, null, [], ct), Response);
		page.ShouldMatchPageFields();
		page.Should().BeEquivalentTo(
			new { Id = 21, Keyword = "example.com", SearchType = "domain", ResultsCount = 40, ResultsFetched = 38, SearchParams = "p", DbDate = 20261101L, IsElastic = false, Total = 40L, HiddenCount = 2L },
			o => o.ExcludingMissingMembers());
	}

	[Fact]
	public async Task Delete_PostsToSource()
	{
		var call = await TestClient.CaptureAsync<TenableAsmClient>((c, ct) => c.Sources.DeleteAsync(21, ct), """{"id": 21}""");
		call.ShouldBe(HttpMethod.Post, "/api/1.0/source/21/delete");

		var deleted = await TestClient.ReadAsync<TenableAsmClient, Source>((c, ct) => c.Sources.DeleteAsync(21, ct), """{"id": 21}""");
		deleted.Id.Should().Be(21);
	}

	[Fact]
	public async Task DeleteMany_PostsIds()
	{
		var call = await TestClient.CaptureAsync<TenableAsmClient>((c, ct) => c.Sources.DeleteManyAsync([21, 22], ct), """{"status": "ok"}""");
		call.ShouldBe(HttpMethod.Post, "/api/1.0/sources/delete", body: "[21,22]");
	}

	[Fact]
	public async Task ReadOnlyClient_SendsSourceReadsAndRefusesSourceWrites()
	{
		await ReadWhenReadOnlyAsync<TenableAsmClient, SourceAssetPage>((c, ct) => c.Sources.GetAsync(5, 1, null, [], ct), """{"id": 5}""");
		await ShouldBeRefusedWhenReadOnlyAsync<TenableAsmClient>((c, ct) => c.Sources.AddAsync(null, new SourceAddRequest { Keyword = "example.com" }, ct), "POST", "source/add");
		await ShouldBeRefusedWhenReadOnlyAsync<TenableAsmClient>((c, ct) => c.Sources.AddIpAsync(new IpSourceAddRequest { Ip = "192.0.2.0/24" }, ct), "POST", "source/ip/add");
		await ShouldBeRefusedWhenReadOnlyAsync<TenableAsmClient>((c, ct) => c.Sources.DeleteAsync(5, ct), "POST", "source/5/delete");
		await ShouldBeRefusedWhenReadOnlyAsync<TenableAsmClient>((c, ct) => c.Sources.DeleteManyAsync([5], ct), "POST", "sources/delete");
		await ShouldBeRefusedWhenReadOnlyAsync<TenableAsmClient>((c, ct) => c.Sources.AddManyAsync(null, ["example.com"], ct), "POST", "sources/add");
	}

	[Fact]
	public Task NotFound_RaisesApiException()
		=> TestClient.ShouldFailAsync<TenableAsmClient>(
			(c, ct) => c.Sources.DeleteAsync(99, ct),
			HttpStatusCode.NotFound,
			"""{"code": "NOT_FOUND", "message": "Source not found"}""",
			"Source not found");

	private static async Task AddShouldPostAsync(Func<TenableAsmClient, CancellationToken, Task<Source>> add, string path, string body, string query = NoQuery)
	{
		var call = await TestClient.CaptureAsync(add, AddedJson);
		call.ShouldBe(HttpMethod.Post, path, query, body: body);

		var added = await TestClient.ReadAsync(add, AddedJson);
		added.Should().BeEquivalentTo(new Source { Id = 21, Keyword = "example.com", ResultsCount = 0, ResultsFetched = 0, DbDate = 20261101 });
		await ShouldBeRefusedWhenReadOnlyAsync(add, "POST", path.Replace("/api/1.0/", "", StringComparison.Ordinal));
	}
}
