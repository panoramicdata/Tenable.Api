using System.Net;
using Tenable.Api.Platform.Models.Paging;
using Tenable.Api.Platform.Models.Tags;

namespace Tenable.Api.Test.Platform;

public partial class PlatformTagsTests
{
	private const string CategoryId = "580e6703-2e60-4c8a-82ef-675fcc3f036d";
	private const string AssetId = "c712813b-ce97-4d48-b9f2-b51bfa636dd7";

	private const string CategoryJson = """
		{"uuid": "580e6703-2e60-4c8a-82ef-675fcc3f036d", "created_at": "2025-12-31T20:43:36.496Z", "created_by": "user3@example.com",
		 "updated_at": "2025-12-31T20:43:37Z", "updated_by": "user4@example.com", "name": "Location", "description": "Where the asset is.", "reserved": false}
		""";

	[Fact]
	public async Task ListAssetTags_ReadsTags()
	{
		const string Response = """
			{"tags": [{"value_uuid": "173c3f3c-cb25-4f35-97e8-26b83f50c38d", "category_name": "location", "asset_uuid": "c712813b-ce97-4d48-b9f2-b51bfa636dd7",
			  "created_at": "2025-12-31T16:29:40Z", "source": "static", "value": "Chicago", "created_by": "8ba8728a-04c8-4694-bdb3-c94e04ba3ccf",
			  "category_uuid": "e50a526c-966f-4b80-a641-6dd359b8202e", "container_uuid": "154a05bd-3f27-495a-a001-a659c24eb1a4", "product": "VM"}]}
			""";
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.Tags.ListAssetTagsAsync(Guid.Parse(AssetId), ct), Response);
		call.ShouldBe(HttpMethod.Get, "/tags/assets/" + AssetId + "/assignments");

		var tags = await ReadWhenReadOnlyAsync<TenableCloudClient, AssetTagList>((c, ct) => c.Platform.Tags.ListAssetTagsAsync(Guid.Parse(AssetId), ct), Response);
		tags.Tags.Should().ContainSingle().Which.Should().BeEquivalentTo(new AssetTag
		{
			ValueUuid = "173c3f3c-cb25-4f35-97e8-26b83f50c38d",
			CategoryName = "location",
			AssetUuid = AssetId,
			CreatedAt = new DateTimeOffset(2025, 12, 31, 16, 29, 40, TimeSpan.Zero),
			Source = "static",
			Value = "Chicago",
			CreatedBy = "8ba8728a-04c8-4694-bdb3-c94e04ba3ccf",
			CategoryUuid = "e50a526c-966f-4b80-a641-6dd359b8202e",
			ContainerUuid = "154a05bd-3f27-495a-a001-a659c24eb1a4",
			Product = "VM"
		});
	}

	[Fact]
	public async Task Assign_PostsAssetsAndTags()
	{
		var request = new AssetTagAssignmentRequest { Action = AssetTagAction.Remove, Assets = [Guid.Parse(AssetId)], Tags = [Guid.Parse(CategoryId)] };
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.Tags.AssignAsync(request, ct), """{"job_uuid": "job-1"}""");
		call.ShouldBe(HttpMethod.Post, "/tags/assets/assignments", body: $$"""{"action":"remove","assets":["{{AssetId}}"],"tags":["{{CategoryId}}"]}""");

		var job = await TestClient.ReadAsync<TenableCloudClient, AssetTagJob>((c, ct) => c.Platform.Tags.AssignAsync(request, ct), """{"job_uuid": "job-1"}""");
		job.JobUuid.Should().Be("job-1");
	}

	[Fact]
	public async Task ListAssetFilters_ReadsFilters()
	{
		const string Response = """
			{"filters": [{"name": "fqdn", "readable_name": "DNS", "operators": ["eq", "match"],
			  "control": {"readable_regex": "e.g. mail01.example.com", "type": "dropdown", "regex": ".*", "list": ["a", {"name": "B", "value": "b"}]}}]}
			""";
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.Tags.ListAssetFiltersAsync(ct), Response);
		call.ShouldBe(HttpMethod.Get, "/tags/assets/filters");

		var filters = await TestClient.ReadAsync<TenableCloudClient, AssetTagFilterList>((c, ct) => c.Platform.Tags.ListAssetFiltersAsync(ct), Response);
		var filter = filters.Filters.Should().ContainSingle().Subject;
		filter.Should().BeEquivalentTo(new { Name = "fqdn", ReadableName = "DNS" });
		filter.Operators.Should().Equal("eq", "match");
		filter.Control.Should().BeEquivalentTo(new { ReadableRegex = "e.g. mail01.example.com", Type = "dropdown", Regex = ".*" });
		filter.Control!.List.Should().HaveCount(2);
		filter.Control.List[0].GetString().Should().Be("a");
		filter.Control.List[1].GetProperty("value").GetString().Should().Be("b");
	}

	[Fact]
	public async Task ListCategories_SendsOptionsAndReadsCategories()
	{
		var response = $$"""{"categories": [{{CategoryJson}}], "pagination": {"offset": 0, "limit": 5000, "total": 4, "sort": [{"name": "name", "order": "asc"}]} }""";
		var options = new PlatformFilteredListOptions { Filters = ["name:eq:Location"], FilterType = "or", Limit = 5000 };
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.Tags.ListCategoriesAsync(options, ct), response);
		call.ShouldBe(HttpMethod.Get, "/tags/categories", "?f=name%3Aeq%3ALocation&ft=or&limit=5000");

		var list = await ReadWhenReadOnlyAsync<TenableCloudClient, TagCategoryList>((c, ct) => c.Platform.Tags.ListCategoriesAsync(null, ct), response);
		list.Pagination!.Total.Should().Be(4);
		list.Categories.Should().ContainSingle().Which.Should().BeEquivalentTo(new TagCategory
		{
			Uuid = CategoryId,
			CreatedAt = new DateTimeOffset(2025, 12, 31, 20, 43, 36, 496, TimeSpan.Zero),
			CreatedBy = "user3@example.com",
			UpdatedAt = new DateTimeOffset(2025, 12, 31, 20, 43, 37, TimeSpan.Zero),
			UpdatedBy = "user4@example.com",
			Name = "Location",
			Description = "Where the asset is.",
			Reserved = false
		});
	}

	[Fact]
	public async Task CreateAndUpdateCategory_SendCategory()
	{
		var request = new TagCategoryRequest { Name = "Location", Description = "Where the asset is." };
		const string Body = """{"name":"Location","description":"Where the asset is."}""";
		var create = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.Tags.CreateCategoryAsync(request, ct), CategoryJson);
		create.ShouldBe(HttpMethod.Post, "/tags/categories", body: Body);

		var update = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.Tags.UpdateCategoryAsync(Guid.Parse(CategoryId), request, ct), CategoryJson);
		update.ShouldBe(HttpMethod.Put, "/tags/categories/" + CategoryId, body: Body);

		var category = await TestClient.ReadAsync<TenableCloudClient, TagCategory>((c, ct) => c.Platform.Tags.UpdateCategoryAsync(Guid.Parse(CategoryId), request, ct), CategoryJson);
		category.Name.Should().Be("Location");
	}

	[Fact]
	public async Task GetAndDeleteCategory_AddressCategory()
	{
		var get = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.Tags.GetCategoryAsync(Guid.Parse(CategoryId), ct), CategoryJson);
		get.ShouldBe(HttpMethod.Get, "/tags/categories/" + CategoryId);

		var delete = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.Tags.DeleteCategoryAsync(Guid.Parse(CategoryId), ct), "{}");
		delete.ShouldBe(HttpMethod.Delete, "/tags/categories/" + CategoryId);
	}

	[Fact]
	public async Task Writes_AreRefusedWhenReadOnly()
	{
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.Platform.Tags.CreateValueAsync(new TagValueCreateRequest { Value = "v" }, ct), "POST", "tags/values");
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.Platform.Tags.UpdateCategoryAsync(Guid.Parse(CategoryId), new TagCategoryRequest { Name = "n" }, ct), "PUT", "tags/categories/" + CategoryId);
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.Platform.Tags.DeleteCategoryAsync(Guid.Parse(CategoryId), ct), "DELETE", "tags/categories/" + CategoryId);
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.Platform.Tags.UpdateValueAsync(Guid.Parse(CategoryId), new TagValueUpdateRequest(), ct), "PUT", "tags/values/" + CategoryId);
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.Platform.Tags.CreateCategoryAsync(new TagCategoryRequest { Name = "n" }, ct), "POST", "tags/categories");
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.Platform.Tags.DeleteValueAsync(Guid.Parse(CategoryId), ct), "DELETE", "tags/values/" + CategoryId);
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.Platform.Tags.DeleteValuesAsync(new TagValueDeleteRequest { Values = [] }, ct), "POST", "tags/values/delete-requests");
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>(
			(c, ct) => c.Platform.Tags.AssignAsync(new AssetTagAssignmentRequest { Action = AssetTagAction.Add, Assets = [], Tags = [] }, ct), "POST", "tags/assets/assignments");
	}

	[Fact]
	public Task NotFound_RaisesApiException()
		=> TestClient.ShouldFailAsync<TenableCloudClient>(
			(c, ct) => c.Platform.Tags.GetCategoryAsync(Guid.Parse(CategoryId), ct),
			HttpStatusCode.NotFound,
			"""{"error": "Category not found"}""",
			"Category not found");

	private static ListPagination Pagination(int total) => new() { Offset = 0, Limit = 5000, Total = total };
}
