using System.Net;
using Tenable.Api.Models;
using Tenable.Api.Platform.Models.Exclusions;
using Tenable.Api.Platform.Models.Paging;
using static Tenable.Api.Test.Support.PlatformExclusionsTestKit;

namespace Tenable.Api.Test.Platform;

public class PlatformExclusionsTests
{
	private static readonly string ExclusionJson = $$"""
		{"uuid": "84a77c2f-b4db-4bd5-9bd3-d3cb078875aa", "members": "host.example.com, 192.0.2.1, 192.0.2.1-192.0.2.255", "name": "My-Exclusion",
		"description": "My description.", "id": 1000107, "schedule": {{ScheduleJson}}, "creation_date": 1777495227, "last_modification_date": 1777495228,
		"network_id": "00000000-0000-0000-0000-000000000000"}
		""";

	private static readonly string RequestBody = $$"""{"name":"My-Exclusion","description":"My description.","members":"host.example.com, 192.0.2.1","schedule":{{ScheduleBody}},"network_id":"00000000-0000-0000-0000-000000000000"}""";

	[Fact]
	public async Task List_SendsPagingAndReadsExclusions()
	{
		var json = $$$"""{"exclusions": [{{{ExclusionJson}}}], "pagination": {"total": 1379, "limit": 200, "offset": 1000, "sort": "last_modification_date:desc"}}""";
		var options = new PlatformListOptions { Limit = 200, Offset = 1000, Sort = "last_modification_date:desc" };
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.Exclusions.ListAsync(options, ct), json);
		call.ShouldBe(HttpMethod.Get, "/exclusions", "?limit=200&offset=1000&sort=last_modification_date%3Adesc");

		var list = await ReadWhenReadOnlyAsync<TenableCloudClient, ExclusionList>((c, ct) => c.Platform.Exclusions.ListAsync(null, ct), json);
		list.Exclusions.Should().ContainSingle().Which.Should().BeEquivalentTo(ExpectedExclusion());
		list.Pagination.Should().BeEquivalentTo(new ExclusionPagination { Total = 1379, Limit = 200, Offset = 1000, Sort = "last_modification_date:desc" });
	}

	[Fact]
	public async Task List_WithoutOptions_SendsNoQuery()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.Exclusions.ListAsync(null, ct), """{"exclusions": []}""");
		call.ShouldBe(HttpMethod.Get, "/exclusions");
	}

	[Fact]
	public async Task Create_PostsExclusion()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.Exclusions.CreateAsync(Request(), ct), ExclusionJson);
		call.ShouldBe(HttpMethod.Post, "/exclusions", body: RequestBody);

		var created = await TestClient.ReadAsync<TenableCloudClient, Exclusion>((c, ct) => c.Platform.Exclusions.CreateAsync(Request(), ct), ExclusionJson);
		created.Should().BeEquivalentTo(ExpectedExclusion());
	}

	[Fact]
	public async Task Get_GetsExclusionByIdOrUuid()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.Exclusions.GetAsync("84a77c2f-b4db-4bd5-9bd3-d3cb078875aa", ct), ExclusionJson);
		call.ShouldBe(HttpMethod.Get, "/exclusions/84a77c2f-b4db-4bd5-9bd3-d3cb078875aa");
	}

	[Fact]
	public async Task Update_PutsExclusion()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.Exclusions.UpdateAsync("1000107", Request(), ct), ExclusionJson);
		call.ShouldBe(HttpMethod.Put, "/exclusions/1000107", body: RequestBody);

		var always = await TestClient.CaptureAsync<TenableCloudClient>(
			(c, ct) => c.Platform.Exclusions.UpdateAsync("1000107", new ExclusionRequest { Name = "n", Members = "192.0.2.9", Schedule = new ExclusionSchedule { Enabled = false } }, ct), ExclusionJson);
		always.Body.Should().Be("""{"name":"n","members":"192.0.2.9","schedule":{"enabled":false}}""");
	}

	[Fact]
	public async Task Delete_DeletesExclusion()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.Exclusions.DeleteAsync("1000107", ct), "{}");
		call.ShouldBe(HttpMethod.Delete, "/exclusions/1000107");
	}

	[Fact]
	public async Task Import_PostsFileAndReadsExclusions()
	{
		var request = new ExclusionImportRequest { File = new TenableFile("exclusions.csv", "name,members\nRouters,192.0.2.1"u8.ToArray(), "text/csv") };
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.Exclusions.ImportAsync(request, ct), $"[{ExclusionJson}]");
		call.Method.Should().Be(HttpMethod.Post);
		call.Uri.AbsolutePath.Should().Be("/exclusions/import");
		call.ContentType.Should().Be("multipart/form-data");
		var part = call.Parts.Should().ContainSingle().Subject;
		part.Name.Should().Be("file");
		part.FileName.Should().Be("exclusions.csv");
		part.ContentType.Should().Be("text/csv");
		part.Text.Should().Be("name,members\nRouters,192.0.2.1");

		var imported = await TestClient.ReadAsync<TenableCloudClient, IReadOnlyList<Exclusion>>((c, ct) => c.Platform.Exclusions.ImportAsync(request, ct), $"[{ExclusionJson}]");
		imported.Should().ContainSingle().Which.Should().BeEquivalentTo(ExpectedExclusion());
	}

	[Fact]
	public async Task Writes_AreRefusedWhenReadOnly()
	{
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.Platform.Exclusions.CreateAsync(Request(), ct), "POST", "exclusions");
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.Platform.Exclusions.UpdateAsync("1", Request(), ct), "PUT", "exclusions/1");
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.Platform.Exclusions.DeleteAsync("1", ct), "DELETE", "exclusions/1");
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>(
			(c, ct) => c.Platform.Exclusions.ImportAsync(new ExclusionImportRequest { File = new TenableFile("e.csv", new byte[] { 1 }) }, ct), "POST", "exclusions/import");
	}

	[Fact]
	public Task NotFound_RaisesApiException()
		=> TestClient.ShouldFailAsync<TenableCloudClient>(
			(c, ct) => c.Platform.Exclusions.GetAsync("99", ct),
			HttpStatusCode.NotFound,
			"""{"error": "Exclusion not found"}""",
			"Exclusion not found");

	private static ExclusionRequest Request() => new()
	{
		Name = "My-Exclusion",
		Description = "My description.",
		Members = "host.example.com, 192.0.2.1",
		Schedule = Schedule(),
		NetworkId = "00000000-0000-0000-0000-000000000000"
	};

	private static Exclusion ExpectedExclusion() => new()
	{
		Uuid = "84a77c2f-b4db-4bd5-9bd3-d3cb078875aa",
		Members = "host.example.com, 192.0.2.1, 192.0.2.1-192.0.2.255",
		Name = "My-Exclusion",
		Description = "My description.",
		Id = 1000107,
		Schedule = Schedule(),
		CreationDate = DateTimeOffset.FromUnixTimeSeconds(1777495227),
		LastModificationDate = DateTimeOffset.FromUnixTimeSeconds(1777495228),
		NetworkId = "00000000-0000-0000-0000-000000000000"
	};
}
