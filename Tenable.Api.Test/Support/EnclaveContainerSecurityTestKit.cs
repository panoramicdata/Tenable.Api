using System.Text.Json;
using Tenable.Api.Enclave.Models;

namespace Tenable.Api.Test.Support;

/// <summary>Shared requests, responses and assertions of the Container Security search, count and export tests.</summary>
internal static class EnclaveContainerSecurityTestKit
{
	public const string Prefix = "/public/consec/api/v1/";

	public const string SearchJson = """{"fields":["name","tag"],"filter":{"and":[{"property":"name","operator":"wc","value":"nginx*"},{"not":{"property":"severity","operator":"eq","value":"LOW"}},{"or":[{"property":"vulns_count","operator":"gt","value":3}]}]},"limit":50,"next":"cursor-1","sort":[{"property":"name","order":"desc"}]}""";

	public const string ExportJson = """{"fields":["asset_id"],"filter":{"and":[{"property":"image.asset_id","operator":"eq","value":["8f14e45f-ceea-467a-9575-4f1b3d6e5a10"]}]},"limit":100}""";

	private static readonly string[] ExportAssetIds = ["8f14e45f-ceea-467a-9575-4f1b3d6e5a10"];

	public const string CountJson = """{"total": 42}""";

	public const string PaginationJson = """{"total": 120, "total_exceeds": null, "next": "cursor-2"}""";

	public static SearchRequest Search() => new()
	{
		Fields = ["name", "tag"],
		Filter = new QueryFilter
		{
			And =
			[
				new QueryFilter { Property = "name", Operator = "wc", Value = JsonSerializer.SerializeToElement("nginx*") },
				new QueryFilter { Not = new QueryFilter { Property = "severity", Operator = "eq", Value = JsonSerializer.SerializeToElement("LOW") } },
				new QueryFilter { Or = [new QueryFilter { Property = "vulns_count", Operator = "gt", Value = JsonSerializer.SerializeToElement(3) }] }
			]
		},
		Limit = 50,
		Next = "cursor-1",
		Sort = [new QuerySort { Property = "name", Order = SortOrder.Descending }]
	};

	public static ExportRequest Export() => new()
	{
		Fields = ["asset_id"],
		Filter = new QueryFilter
		{
			And = [new QueryFilter { Property = "image.asset_id", Operator = "eq", Value = JsonSerializer.SerializeToElement(ExportAssetIds) }]
		},
		Limit = 100
	};

	/// <summary>A search page holding <paramref name="itemJson"/>.</summary>
	public static string Page(string itemJson) => $$"""{"items": [{{itemJson}}], "pagination": {{PaginationJson}}}""";

	/// <summary>Asserts a search page's paging state, as <see cref="PaginationJson"/> gives it.</summary>
	public static void ShouldHaveEnclavePagination<T>(this SearchPage<T> page)
		=> page.Pagination.Should().BeEquivalentTo(new SearchPagination { Total = 120, TotalExceeds = null, Next = "cursor-2" });

	/// <summary>
	/// Asserts that <paramref name="search"/> and <paramref name="count"/> post <see cref="SearchJson"/> to
	/// <c>{grid}/search</c> and <c>{grid}/search/count</c>, that a read-only client sends both, and returns the page read.
	/// </summary>
	public static async Task<SearchPage<T>> ShouldSearchEnclaveGridAsync<T>(
		string grid,
		Func<TenableEnclaveClient, SearchRequest, CancellationToken, Task<SearchPage<T>>> search,
		Func<TenableEnclaveClient, SearchRequest, CancellationToken, Task<CountResult>> count,
		string itemJson)
	{
		var call = await TestClient.CaptureAsync<TenableEnclaveClient>((c, ct) => search(c, Search(), ct), Page(itemJson));
		call.ShouldBe(HttpMethod.Post, Prefix + grid + "/search", body: SearchJson);

		var countCall = await TestClient.CaptureAsync<TenableEnclaveClient>((c, ct) => count(c, Search(), ct), CountJson);
		countCall.ShouldBe(HttpMethod.Post, Prefix + grid + "/search/count", body: SearchJson);

		var counted = await ReadWhenReadOnlyAsync<TenableEnclaveClient, CountResult>((c, ct) => count(c, new SearchRequest(), ct), CountJson);
		counted.Total.Should().Be(42);

		var page = await ReadWhenReadOnlyAsync<TenableEnclaveClient, SearchPage<T>>((c, ct) => search(c, new SearchRequest(), ct), Page(itemJson));
		page.ShouldHaveEnclavePagination();
		return page;
	}
}
