using System.Net;
using Tenable.Api.WebAppScanning.Models;
using static Tenable.Api.Test.Support.RecordedCallAssertions;
using static Tenable.Api.Test.WebAppScanning.WasTestData;

using static Tenable.Api.Test.WebAppScanning.WasConfigsTestsData;

namespace Tenable.Api.Test.WebAppScanning;

public partial class WasConfigsTests
{
	private const string ConfigPath = "/was/v2/configs/8e1b7a5a-1d0b-4c39-9d6e-2b3f4a5c6d7e";

	private static string RequestJson =>
		"""{"name":"Example","targets":["https://www.example.com"],"owner_id":"aaaaaaaa-bbbb-4ccc-8ddd-eeeeeeeeeeee","template_id":"bbbbbbbb-cccc-4ddd-8eee-ffffffffffff","folder_id":"cccccccc-dddd-4eee-8fff-000000000000","scanner_id":12,"default_permissions":16,"""
		+ CommonJson + "}";

	private const string ReferenceJson = """
		{"config_id": "8e1b7a5a-1d0b-4c39-9d6e-2b3f4a5c6d7e", "container_id": "container-1", "owner_id": "aaaaaaaa-bbbb-4ccc-8ddd-eeeeeeeeeeee",
		"template_id": "bbbbbbbb-cccc-4ddd-8eee-ffffffffffff", "user_template_id": "99999999-aaaa-4bbb-8ccc-dddddddddddd"}
		""";

	private static WasScanConfigReference ExpectedReference => new()
	{
		ConfigId = ConfigId,
		ContainerId = "container-1",
		OwnerId = OwnerId,
		TemplateId = TemplateId,
		UserTemplateId = Guid.Parse("99999999-aaaa-4bbb-8ccc-dddddddddddd")
	};

	[Fact]
	public async Task Search_PostsFilterAndIsAllowedWhenReadOnly()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.WebAppScanning.Configurations.SearchAsync(Paging, Filter(), ct), "{}");
		call.ShouldBe(HttpMethod.Post, "/was/v2/configs/search", PagingQuery, FilterJson);

		const string json = $$$"""
			{"pagination": {{{PaginationJson}}}, "items": [{"config_id": "8e1b7a5a-1d0b-4c39-9d6e-2b3f4a5c6d7e", "owner_id": "aaaaaaaa-bbbb-4ccc-8ddd-eeeeeeeeeeee",
			"container_id": "container-1", "template_id": "bbbbbbbb-cccc-4ddd-8eee-ffffffffffff", "name": "Example", "description": "Weekly scan",
			"target": "https://www.example.com", "target_count": 1, "is_shared": true, "user_permissions": "configure",
			"schedule": {{{ScheduleJson}}}, "last_scan": {{{ScanJson}}},
			"user_template": {"user_template_id": "99999999-aaaa-4bbb-8ccc-dddddddddddd", "name": "Mine"},
			"created_at": "2026-11-01T10:00:00Z", "updated_at": "2026-11-01T11:00:00Z"}]}
			""";
		var page = await ReadWhenReadOnlyAsync<TenableCloudClient, WasPage<WasScanConfigSummary>>((c, ct) => c.WebAppScanning.Configurations.SearchAsync(null, new WasFilter(), ct), json);
		page.Pagination.Should().BeEquivalentTo(ExpectedPagination);
		page.Items.Should().ContainSingle().Which.Should().BeEquivalentTo(
			new WasScanConfigSummary
			{
				ConfigId = ConfigId,
				OwnerId = OwnerId,
				ContainerId = "container-1",
				TemplateId = TemplateId,
				Name = "Example",
				Description = "Weekly scan",
				Target = "https://www.example.com",
				TargetCount = 1,
				IsShared = true,
				UserPermissions = "configure",
				Schedule = Schedule(),
				LastScan = ExpectedScan(),
				UserTemplate = new WasUserTemplateReference { UserTemplateId = Guid.Parse("99999999-aaaa-4bbb-8ccc-dddddddddddd"), Name = "Mine" },
				CreatedAt = At(10, 0),
				UpdatedAt = At(11, 0)
			},
			WithoutJsonElements);
	}

	[Fact]
	public async Task Get_ReadsEveryField()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.WebAppScanning.Configurations.GetAsync(ConfigId, ct), "{}");
		call.ShouldBe(HttpMethod.Get, ConfigPath);

		ShouldMatchExpectedConfig(await TestClient.ReadAsync<TenableCloudClient, WasScanConfig>((c, ct) => c.WebAppScanning.Configurations.GetAsync(ConfigId, ct), ConfigJson));
	}

	[Fact]
	public async Task Create_PostsEveryFieldAndReadsReference()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.WebAppScanning.Configurations.CreateAsync(FullRequest(), ct), ReferenceJson);
		call.ShouldBe(HttpMethod.Post, "/was/v2/configs", body: RequestJson);

		var reference = await TestClient.ReadAsync<TenableCloudClient, WasScanConfigReference>((c, ct) => c.WebAppScanning.Configurations.CreateAsync(FullRequest(), ct), ReferenceJson);
		reference.Should().BeEquivalentTo(ExpectedReference);
	}

	[Fact]
	public async Task Upsert_PutsMinimalRequest()
	{
		var request = new WasScanConfigRequest { Name = "Example", Targets = ["https://www.example.com"], OwnerId = OwnerId, TemplateId = TemplateId };
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.WebAppScanning.Configurations.UpsertAsync(ConfigId, request, ct), ReferenceJson);
		call.ShouldBe(
			HttpMethod.Put,
			ConfigPath,
			body: """{"name":"Example","targets":["https://www.example.com"],"owner_id":"aaaaaaaa-bbbb-4ccc-8ddd-eeeeeeeeeeee","template_id":"bbbbbbbb-cccc-4ddd-8eee-ffffffffffff"}""");

		var reference = await TestClient.ReadAsync<TenableCloudClient, WasScanConfigReference>((c, ct) => c.WebAppScanning.Configurations.UpsertAsync(ConfigId, request, ct), ReferenceJson);
		reference.Should().BeEquivalentTo(ExpectedReference);
	}

	[Fact]
	public async Task Move_PatchesFolderName()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.WebAppScanning.Configurations.MoveAsync(ConfigId, new WasConfigMoveRequest { FolderName = "Production" }, ct), "{}");
		call.ShouldBe(HttpMethod.Patch, ConfigPath, body: """{"folder_name":"Production"}""");
	}

	[Fact]
	public async Task Delete_DeletesConfiguration()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.WebAppScanning.Configurations.DeleteAsync(ConfigId, ct), "{}");
		call.ShouldBe(HttpMethod.Delete, ConfigPath);
	}

	[Fact]
	public async Task GetStatus_ReadsTrackingStatus()
	{
		var trackingId = Guid.Parse("dddddddd-eeee-4fff-8000-111111111111");
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.WebAppScanning.Configurations.GetStatusAsync(ConfigId, trackingId, ct), "{}");
		call.ShouldBe(HttpMethod.Get, ConfigPath + "/status/dddddddd-eeee-4fff-8000-111111111111");

		var status = await TestClient.ReadAsync<TenableCloudClient, WasConfigTrackingStatus>(
			(c, ct) => c.WebAppScanning.Configurations.GetStatusAsync(ConfigId, trackingId, ct), """{"tracking_status": "completed"}""");
		status.TrackingStatus.Should().Be("completed");
	}

	[Fact]
	public async Task ExportForCiCd_ReturnsTheHoconFile()
	{
		byte[] hocon = "wasConfig { name = \"Example\" }"u8.ToArray();
		var stub = new StubHandler();
		stub.EnqueueFile(hocon, "application/octet-stream", "config.conf");
		using var client = TestClient.Create<TenableCloudClient>(stub);

		using var content = await client.WebAppScanning.Configurations.ExportForCiCdAsync(ConfigId, TestContext.Current.CancellationToken);

		(await content.ReadAsByteArrayAsync(TestContext.Current.CancellationToken)).Should().Equal(hocon);
		stub.Calls.Should().ContainSingle().Which.ShouldBe(HttpMethod.Get, "/api/v3/export/configs/8e1b7a5a-1d0b-4c39-9d6e-2b3f4a5c6d7e");
	}

	[Fact]
	public async Task GetRemediation_ReadsConfiguration()
	{
		var vulnId = Guid.Parse("44444444-5555-4666-8777-888888888888");
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.WebAppScanning.Configurations.GetRemediationAsync(vulnId, ct), "{}");
		call.ShouldBe(HttpMethod.Get, "/api/v3/export/configs/remediation/44444444-5555-4666-8777-888888888888");

		ShouldMatchExpectedConfig(await TestClient.ReadAsync<TenableCloudClient, WasScanConfig>((c, ct) => c.WebAppScanning.Configurations.GetRemediationAsync(vulnId, ct), ConfigJson));
	}

	[Fact]
	public async Task Writes_AreRefusedWhenReadOnly()
	{
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.WebAppScanning.Configurations.CreateAsync(FullRequest(), ct), "POST", "was/v2/configs");
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.WebAppScanning.Configurations.UpsertAsync(ConfigId, FullRequest(), ct), "PUT", ConfigPath);
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>(
			(c, ct) => c.WebAppScanning.Configurations.MoveAsync(ConfigId, new WasConfigMoveRequest { FolderName = "x" }, ct), "PATCH", ConfigPath);
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.WebAppScanning.Configurations.DeleteAsync(ConfigId, ct), "DELETE", ConfigPath);
	}

	[Fact]
	public Task Conflict_RaisesApiException()
		=> TestClient.ShouldFailAsync<TenableCloudClient>(
			(c, ct) => c.WebAppScanning.Configurations.DeleteAsync(ConfigId, ct),
			HttpStatusCode.Conflict,
			"""{"error": "A scan is running"}""",
			"A scan is running");

	[Fact]
	public void Groups_AreCreatedOnceAndReused()
	{
		using var client = TestClient.Create<TenableCloudClient>(new StubHandler());
		var was = client.WebAppScanning;

		was.Should().BeSameAs(client.WebAppScanning);
		was.Applications.Should().BeSameAs(was.Applications);
		was.Configurations.Should().BeSameAs(was.Configurations);
		was.Exports.Should().BeSameAs(was.Exports);
		was.Filters.Should().BeSameAs(was.Filters);
		was.Folders.Should().BeSameAs(was.Folders);
		was.Plugins.Should().BeSameAs(was.Plugins);
		was.Scans.Should().BeSameAs(was.Scans);
		was.Templates.Should().BeSameAs(was.Templates);
		was.Vulnerabilities.Should().BeSameAs(was.Vulnerabilities);
	}
}
