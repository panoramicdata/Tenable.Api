using System.Net;
using System.Text.Json;
using Tenable.Api.Asm.Models;
using static Tenable.Api.Test.Support.RecordedCallAssertions;

namespace Tenable.Api.Test.Asm;

public class AsmTagsTests
{
	private const string TagJson = """{"id": 7, "name": "Prod", "order": 2, "updated_at": "2026-11-01T10:00:00Z", "hash": "abc", "value_type": "keyword"}""";

	[Fact]
	public async Task List_SendsRecentAndReadsTags()
	{
		var call = await TestClient.CaptureAsync<TenableAsmClient>((c, ct) => c.Tags.ListAsync(true, ct), $"[{TagJson}]");
		call.ShouldBe(HttpMethod.Get, "/api/1.0/tags", "?recent=true");

		var tags = await TestClient.ReadAsync<TenableAsmClient, IReadOnlyList<Tag>>((c, ct) => c.Tags.ListAsync(null, ct), $$"""[{{TagJson}}, {"id": 8, "name": "Dev", "value_type": null}]""");
		tags.Should().HaveCount(2);
		tags[0].Should().BeEquivalentTo(new Tag { Id = 7, Name = "Prod", Order = 2, UpdatedAt = new DateTimeOffset(2026, 11, 1, 10, 0, 0, TimeSpan.Zero), Hash = "abc", ValueType = TagValueType.Keyword });
		tags[1].ValueType.Should().BeNull();
	}

	[Fact]
	public async Task List_WithoutRecent_SendsNoQuery()
	{
		var call = await TestClient.CaptureAsync<TenableAsmClient>((c, ct) => c.Tags.ListAsync(null, ct), "[]");
		call.ShouldBe(HttpMethod.Get, "/api/1.0/tags");
	}

	[Fact]
	public async Task Search_PostsKeywordAndIsAllowedWhenReadOnly()
	{
		var request = new TagSearchRequest { Keyword = "pro d" };
		var call = await TestClient.CaptureAsync<TenableAsmClient>((c, ct) => c.Tags.SearchAsync(request, ct), "[]");
		call.ShouldBe(HttpMethod.Post, "/api/1.0/tags/search", body: "keyword=pro+d", contentType: Form);

		var found = await ReadWhenReadOnlyAsync<TenableAsmClient, IReadOnlyList<Tag>>((c, ct) => c.Tags.SearchAsync(request, ct), $"[{TagJson}]");
		found.Should().ContainSingle().Which.Name.Should().Be("Prod");
	}

	[Fact]
	public async Task Create_PostsFormAndReadsTag()
	{
		var call = await TestClient.CaptureAsync<TenableAsmClient>(
			(c, ct) => c.Tags.CreateAsync(new TagCreateRequest { Name = "Cost centre", ValueType = TagValueType.FullText }, ct),
			TagJson);
		call.ShouldBe(HttpMethod.Post, "/api/1.0/tag/create", body: "name=Cost+centre&value_type=fulltext", contentType: Form);

		var plain = await TestClient.CaptureAsync<TenableAsmClient>((c, ct) => c.Tags.CreateAsync(new TagCreateRequest { Name = "Prod" }, ct), TagJson);
		plain.Body.Should().Be("name=Prod", "an unset value type is omitted, which creates a plain tag");

		var tag = await TestClient.ReadAsync<TenableAsmClient, Tag>((c, ct) => c.Tags.CreateAsync(new TagCreateRequest { Name = "Prod" }, ct), TagJson);
		tag.Id.Should().Be(7);
	}

	[Fact]
	public async Task Update_PostsFormToTag()
	{
		var call = await TestClient.CaptureAsync<TenableAsmClient>((c, ct) => c.Tags.UpdateAsync(7, new TagUpdateRequest { Name = "Production" }, ct), """{"affectedRows": 1}""");
		call.ShouldBe(HttpMethod.Post, "/api/1.0/tag/7/edit", body: "name=Production", contentType: Form);

		var result = await TestClient.ReadAsync<TenableAsmClient, RowsResult>((c, ct) => c.Tags.UpdateAsync(7, new TagUpdateRequest { Name = "Production" }, ct), """{"affectedRows": 1}""");
		result.AffectedRows.Should().Be(1);
	}

	[Fact]
	public async Task Delete_PostsToTag()
	{
		var call = await TestClient.CaptureAsync<TenableAsmClient>((c, ct) => c.Tags.DeleteAsync(7, ct), """{"numberOfRowsDeleted": 1}""");
		call.ShouldBe(HttpMethod.Post, "/api/1.0/tag/7/delete");

		var result = await TestClient.ReadAsync<TenableAsmClient, RowsResult>((c, ct) => c.Tags.DeleteAsync(7, ct), """{"numberOfRowsDeleted": 1}""");
		result.NumberOfRowsDeleted.Should().Be(1);
	}

	[Fact]
	public async Task AddToAssets_PostsJson()
	{
		var request = new TagAssetsRequest
		{
			AssetIds = ["a1", "a2"],
			Tags = [new TagAssignment { Id = 42, Value = JsonSerializer.SerializeToElement("eu-west") }, new TagAssignment { Id = 43 }]
		};
		var call = await TestClient.CaptureAsync<TenableAsmClient>((c, ct) => c.Tags.AddToAssetsAsync(request, ct), """{"added": 3, "notFound": ["a2"]}""");
		call.ShouldBe(HttpMethod.Post, "/api/1.0/tags/bulkadd", body: """{"asset_ids":["a1","a2"],"tags":[{"id":42,"value":"eu-west"},{"id":43}]}""");

		var result = await TestClient.ReadAsync<TenableAsmClient, TagBulkResult>((c, ct) => c.Tags.AddToAssetsAsync(request, ct), """{"added": 3, "notFound": ["a2"]}""");
		result.Added.Should().Be(3);
		result.NotFound.Should().Equal("a2");
	}

	[Fact]
	public async Task AddToFilteredAssets_PostsFilters()
	{
		var call = await TestClient.CaptureAsync<TenableAsmClient>((c, ct) => c.Tags.AddToFilteredAssetsAsync(FilterRequest(), ct), """{"added": 5}""");
		call.ShouldBe(HttpMethod.Post, "/api/1.0/tags/bulkaddfilter", body: FilterRequestJson);
	}

	[Fact]
	public async Task RemoveFromAssets_PostsJson()
	{
		var request = new TagAssetsRequest { AssetIds = ["a1"], Tags = [new TagAssignment { Id = 42 }] };
		var call = await TestClient.CaptureAsync<TenableAsmClient>((c, ct) => c.Tags.RemoveFromAssetsAsync(request, ct), """{"removed": 1, "notFound": []}""");
		call.ShouldBe(HttpMethod.Post, "/api/1.0/tags/bulkremove", body: """{"asset_ids":["a1"],"tags":[{"id":42}]}""");

		var result = await TestClient.ReadAsync<TenableAsmClient, TagBulkResult>((c, ct) => c.Tags.RemoveFromAssetsAsync(request, ct), """{"removed": 1, "notFound": null}""");
		result.Removed.Should().Be(1);
		result.NotFound.Should().BeEmpty("a null list keeps its empty default");
	}

	[Fact]
	public async Task RemoveFromFilteredAssets_PostsFilters()
	{
		var call = await TestClient.CaptureAsync<TenableAsmClient>((c, ct) => c.Tags.RemoveFromFilteredAssetsAsync(FilterRequest(), ct), """{"removed": 5}""");
		call.ShouldBe(HttpMethod.Post, "/api/1.0/tags/bulkremovefilter", body: FilterRequestJson);
	}

	[Fact]
	public async Task Writes_AreRefusedWhenReadOnly()
	{
		await ShouldBeRefusedWhenReadOnlyAsync<TenableAsmClient>((c, ct) => c.Tags.CreateAsync(new TagCreateRequest { Name = "x" }, ct), "POST", "tag/create");
		await ShouldBeRefusedWhenReadOnlyAsync<TenableAsmClient>((c, ct) => c.Tags.UpdateAsync(7, new TagUpdateRequest { Name = "x" }, ct), "POST", "tag/7/edit");
		await ShouldBeRefusedWhenReadOnlyAsync<TenableAsmClient>((c, ct) => c.Tags.DeleteAsync(7, ct), "POST", "tag/7/delete");
		await ShouldBeRefusedWhenReadOnlyAsync<TenableAsmClient>((c, ct) => c.Tags.AddToFilteredAssetsAsync(FilterRequest(), ct), "POST", "tags/bulkaddfilter");
	}

	[Fact]
	public Task NotFound_RaisesApiExceptionWithAsmMessage()
		=> TestClient.ShouldFailAsync<TenableAsmClient>(
			(c, ct) => c.Tags.DeleteAsync(99, ct),
			HttpStatusCode.NotFound,
			"""{"code": "NOT_FOUND", "message": "Tag 99 not found"}""",
			"Tag 99 not found");

	private const string FilterRequestJson = """{"tags":[{"id":42}],"filters":[{"column":"bd.original_hostname","type":"contains","value":"example"},{"or":[{"column":"bd.ip_address","type":"is","value":"192.0.2.1"}]}]}""";

	private static TagFilterRequest FilterRequest() => new()
	{
		Tags = [new TagAssignment { Id = 42 }],
		Filters =
		[
			new AsmFilter { Column = "bd.original_hostname", Type = "contains", Value = "example" },
			new AsmFilter { Or = [new AsmFilter { Column = "bd.ip_address", Type = "is", Value = "192.0.2.1" }] }
		]
	};
}
