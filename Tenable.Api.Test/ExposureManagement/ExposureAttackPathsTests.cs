using System.Net;
using Tenable.Api.ExposureManagement.Models;
using static Tenable.Api.Test.Support.RecordedCallAssertions;

using static Tenable.Api.Test.ExposureManagement.ExposureAttackPathsTestsData;

namespace Tenable.Api.Test.ExposureManagement;

public partial class ExposureAttackPathsTests
{
	private static readonly string[] OpenStatuses = ["to_do", "in_progress"];

	private const string PathsPath = "/api/v1/t1/apa/top-attack-paths/search";

	private const string TechniquesPath = "/api/v1/t1/apa/top-attack-techniques/search";

	private const string PaginationJson = """{"total": 26, "offset": 0, "limit": 100, "sort": {"name": "priority", "order": "desc"}}""";

	private static readonly ExposurePagination ExpectedPagination = new() { Total = 26, Offset = 0, Limit = 100, Sort = new ExposureSort { Name = "priority", Order = "desc" } };

	[Fact]
	public async Task SearchPaths_SendsOptionsAndNestedFilter()
	{
		var options = new AttackPathSearchOptions { Offset = 100, Limit = 200, Sort = "priority:desc", RunAiSummarization = true, ExcludeResolved = false };
		var filter = AttackPathFilter.Group(
			"AND",
			AttackPathFilter.Condition("priority", "gt", 8),
			AttackPathFilter.Group("OR", AttackPathFilter.Condition("path_status", "includes", OpenStatuses)));
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.ExposureManagement.AttackPaths.SearchPathsAsync(options, filter, ct), """{"data": []}""");
		call.ShouldBe(
			HttpMethod.Post,
			PathsPath,
			"?run_ai_summarization=true&exclude_resolved=false&offset=100&limit=200&sort=priority%3Adesc",
			"""{"operator":"AND","value":[{"property":"priority","operator":"gt","value":8},{"operator":"OR","value":[{"property":"path_status","operator":"includes","value":["to_do","in_progress"]}]}]}""");
	}

	[Fact]
	public async Task SearchPaths_WithEmptyFilter_SendsEmptyObjectAndIsAllowedWhenReadOnly()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.ExposureManagement.AttackPaths.SearchPathsAsync(null, new AttackPathFilter(), ct), """{"data": []}""");
		call.ShouldBe(HttpMethod.Post, PathsPath, body: "{}");

		var result = await ReadWhenReadOnlyAsync<TenableCloudClient, AttackPathSearchResult>(
			(c, ct) => c.ExposureManagement.AttackPaths.SearchPathsAsync(null, new AttackPathFilter(), ct),
			$$"""{"data": [{{VectorJson}}], "pagination": {{PaginationJson}}}""");
		result.Pagination.Should().BeEquivalentTo(ExpectedPagination);
		var vector = result.Data.Should().ContainSingle().Subject;
		vector.Should().BeEquivalentTo(ExpectedVector(), WithoutJsonElements);
		vector.Mitigations.Should().ContainSingle().Which.GetProperty("name").GetString().Should().Be("Disable WMI");
		vector.Path!.Segments[0].Relationship!.Properties!.Value.GetRawText().Should().Be("""{"weight": 2}""");
		vector.Techniques[0].Method!.Metadata!.Value.GetProperty("origin").GetString().Should().Be("apa");
		vector.Techniques[0].Mitigations.Should().BeEmpty();
		vector.Nodes[0].Mitigations.Should().BeEmpty();
		vector.GraphNode!.Mitigations.Should().BeEmpty();
	}

	[Fact]
	public async Task SearchTechniques_SendsOptionsAndReadsTechniques()
	{
		var options = new AttackTechniqueSearchOptions { Limit = 100, ExcludeResolved = true };
		var call = await TestClient.CaptureAsync<TenableCloudClient>(
			(c, ct) => c.ExposureManagement.AttackPaths.SearchTechniquesAsync(options, AttackPathFilter.Condition("priority", "eq", "high"), ct),
			"""{"data": []}""");
		call.ShouldBe(HttpMethod.Post, TechniquesPath, "?exclude_resolved=true&limit=100", """{"property":"priority","operator":"eq","value":"high"}""");

		var result = await ReadWhenReadOnlyAsync<TenableCloudClient, AttackTechniqueSearchResult>(
			(c, ct) => c.ExposureManagement.AttackPaths.SearchTechniquesAsync(null, new AttackPathFilter(), ct),
			$$"""{"data": [{{TechniqueJson}}], "pagination": {{PaginationJson}}}""");
		result.Pagination.Should().BeEquivalentTo(ExpectedPagination);
		result.Data.Should().ContainSingle().Which.Should().BeEquivalentTo(ExpectedTechnique());
	}

	[Fact]
	public Task BadRequest_RaisesApiException()
		=> TestClient.ShouldFailAsync<TenableCloudClient>(
			(c, ct) => c.ExposureManagement.AttackPaths.SearchTechniquesAsync(null, AttackPathFilter.Condition("bogus", "eq", 1), ct),
			HttpStatusCode.BadRequest,
			"""{"message": "Unsupported property: bogus"}""",
			"Unsupported property: bogus");

	[Fact]
	public void Groups_AreCreatedOnceAndReused()
	{
		using var client = TestClient.Create<TenableCloudClient>(new StubHandler());
		var api = client.ExposureManagement;

		api.Should().BeSameAs(client.ExposureManagement);
		api.AttackPaths.Should().BeSameAs(api.AttackPaths);
		api.AttackPathExports.Should().BeSameAs(api.AttackPathExports);
		api.Connectors.Should().BeSameAs(api.Connectors);
		api.ExposureView.Should().BeSameAs(api.ExposureView);
		api.Inventory.Should().BeSameAs(api.Inventory);
		api.InventoryExports.Should().BeSameAs(api.InventoryExports);
		api.Tags.Should().BeSameAs(api.Tags);
	}
}
