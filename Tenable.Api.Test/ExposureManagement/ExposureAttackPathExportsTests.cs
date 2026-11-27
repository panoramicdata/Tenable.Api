using System.Net;
using Tenable.Api.ExposureManagement.Models;
using static Tenable.Api.Test.Support.RecordedCallAssertions;

namespace Tenable.Api.Test.ExposureManagement;

public class ExposureAttackPathExportsTests
{
	private static readonly Guid ExportId = Guid.Parse("7f58afba-3d63-4c6d-9693-9554497ea0f9");

	private const string CreatedJson = """{"export_id": "7f58afba-3d63-4c6d-9693-9554497ea0f9"}""";

	private const string FilterJson = """{"operator":"and","value":[{"property":"priority","operator":"eq","value":"critical"}]}""";

	private static AttackPathFilter CriticalOnly() => AttackPathFilter.Group("and", AttackPathFilter.Condition("priority", "eq", "critical"));

	[Fact]
	public async Task ExportPaths_PostsEveryFieldAndIsAllowedWhenReadOnly()
	{
		var request = new AttackPathExportRequest
		{
			FileFormat = ExportFileFormat.Json,
			Filters = CriticalOnly(),
			VectorIds = ["CC5A96068E61D0B1E5DB5D1FD9394813"],
			Columns = ["path_name", "priority"],
			FileName = "paths",
			Sort = new ExportSort { Property = "priority", Direction = "desc" }
		};
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.ExposureManagement.AttackPathExports.ExportPathsAsync(request, ct), CreatedJson);
		call.ShouldBe(
			HttpMethod.Post,
			"/api/v1/export/attack-path",
			body: $$$"""{"file_format":"JSON","filters":{{{FilterJson}}},"vector_ids":["CC5A96068E61D0B1E5DB5D1FD9394813"],"columns":["path_name","priority"],"file_name":"paths","sort":{"property":"priority","direction":"desc"}}""");

		var created = await ReadWhenReadOnlyAsync<TenableCloudClient, ExportCreated>((c, ct) => c.ExposureManagement.AttackPathExports.ExportPathsAsync(request, ct), CreatedJson);
		created.ExportId.Should().Be(ExportId);
	}

	[Fact]
	public async Task ExportTechniques_PostsEveryFieldAndIsAllowedWhenReadOnly()
	{
		var request = new AttackTechniqueExportRequest
		{
			FileFormat = ExportFileFormat.Csv,
			Filters = CriticalOnly(),
			AttackTechniqueIds = ["a1b2c3d4-e5f6-7890-abcd-ef1234567890"],
			Columns = ["mitre_id"],
			FileName = "techniques",
			Sort = new ExportSort { Property = "mitre_id", Direction = "asc" }
		};
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.ExposureManagement.AttackPathExports.ExportTechniquesAsync(request, ct), CreatedJson);
		call.ShouldBe(
			HttpMethod.Post,
			"/api/v1/export/attack-technique",
			body: $$$"""{"file_format":"CSV","filters":{{{FilterJson}}},"attack_technique_ids":["a1b2c3d4-e5f6-7890-abcd-ef1234567890"],"columns":["mitre_id"],"file_name":"techniques","sort":{"property":"mitre_id","direction":"asc"}}""");

		var created = await ReadWhenReadOnlyAsync<TenableCloudClient, ExportCreated>(
			(c, ct) => c.ExposureManagement.AttackPathExports.ExportTechniquesAsync(new AttackTechniqueExportRequest { FileFormat = ExportFileFormat.Csv }, ct),
			CreatedJson);
		created.ExportId.Should().Be(ExportId);
	}

	[Fact]
	public async Task ExportMitreHeatmap_PostsEveryFieldAndIsAllowedWhenReadOnly()
	{
		var request = new MitreHeatmapExportRequest
		{
			FileFormat = ExportFileFormat.Json,
			Filter = new MitreHeatmapFilter { Matrix = "enterprise", Platform = "Windows", Query = "credential", ShowAllTechniques = true, Severities = ["critical", "high"] },
			Columns = ["technique_id"],
			FileName = "heatmap"
		};
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.ExposureManagement.AttackPathExports.ExportMitreHeatmapAsync(request, ct), CreatedJson);
		call.ShouldBe(
			HttpMethod.Post,
			"/api/v1/export/mitre-heatmap",
			body: """{"file_format":"JSON","filter":{"matrix":"enterprise","platform":"Windows","query":"credential","show_all_techniques":true,"severities":["critical","high"]},"columns":["technique_id"],"file_name":"heatmap"}""");

		var created = await ReadWhenReadOnlyAsync<TenableCloudClient, ExportCreated>((c, ct) => c.ExposureManagement.AttackPathExports.ExportMitreHeatmapAsync(request, ct), CreatedJson);
		created.ExportId.Should().Be(ExportId);
	}

	[Fact]
	public async Task GetStatus_ReadsStatus()
	{
		const string json = """{"export_id": "7f58afba-3d63-4c6d-9693-9554497ea0f9", "status": "FINISHED", "submitted_at": "2026-11-01T10:00:00Z", "last_refreshed_at": "2026-11-01T10:05:00Z"}""";
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.ExposureManagement.AttackPathExports.GetStatusAsync(ExportId, ct), json);
		call.ShouldBe(HttpMethod.Get, "/api/v1/export/7f58afba-3d63-4c6d-9693-9554497ea0f9/status");

		var status = await TestClient.ReadAsync<TenableCloudClient, AttackPathExportStatus>((c, ct) => c.ExposureManagement.AttackPathExports.GetStatusAsync(ExportId, ct), json);
		status.Should().BeEquivalentTo(new AttackPathExportStatus
		{
			ExportId = ExportId,
			Status = "FINISHED",
			SubmittedAt = new DateTimeOffset(2026, 11, 1, 10, 0, 0, TimeSpan.Zero),
			LastRefreshedAt = new DateTimeOffset(2026, 11, 1, 10, 5, 0, TimeSpan.Zero)
		});
	}

	[Fact]
	public async Task Download_ReturnsTheFile()
	{
		byte[] csv = "path_name,priority_rating\nKerberoasting,Critical\n"u8.ToArray();
		var stub = new StubHandler();
		stub.EnqueueFile(csv, "application/octet-stream", "attack-paths.csv");
		using var client = TestClient.Create<TenableCloudClient>(stub);

		using var content = await client.ExposureManagement.AttackPathExports.DownloadAsync(ExportId, TestContext.Current.CancellationToken);

		(await content.ReadAsByteArrayAsync(TestContext.Current.CancellationToken)).Should().Equal(csv);
		stub.Calls.Should().ContainSingle().Which.ShouldBe(HttpMethod.Get, "/api/v1/export/7f58afba-3d63-4c6d-9693-9554497ea0f9/download");
	}

	[Fact]
	public Task NotFound_RaisesApiException()
		=> TestClient.ShouldFailAsync<TenableCloudClient>(
			(c, ct) => c.ExposureManagement.AttackPathExports.GetStatusAsync(ExportId, ct),
			HttpStatusCode.NotFound,
			"""{"message": "Export not found"}""",
			"Export not found");
}
