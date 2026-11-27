using System.Net;
using Tenable.Api.VulnerabilityManagement.Models;
using Tenable.Api.WebAppScanning.Models;
using static Tenable.Api.Test.Support.RecordedCallAssertions;

namespace Tenable.Api.Test.WebAppScanning;

public class WasExportsTests
{
	private const string ExportUuid = "a1b2c3d4-e5f6-4a7b-8c9d-0e1f2a3b4c5d";

	private const string ExportPath = "/was/v1/export/vulns/a1b2c3d4-e5f6-4a7b-8c9d-0e1f2a3b4c5d";

	private const string JobJson = """
		"uuid": "a1b2c3d4-e5f6-4a7b-8c9d-0e1f2a3b4c5d", "status": "FINISHED", "reason": "Completed with errors", "total_chunks": 3,
		"chunks_available_count": 2, "empty_chunks_count": 1, "finished_chunks": 3, "num_assets_per_chunk": 50, "filters": {"state": ["OPEN"]},
		"created": 1772144078711
		""";

	private static VulnerabilityExportJob ExpectedJob() => new()
	{
		Uuid = ExportUuid,
		Status = "FINISHED",
		Reason = "Completed with errors",
		TotalChunks = 3,
		ChunksAvailableCount = 2,
		EmptyChunksCount = 1,
		FinishedChunks = 3,
		NumAssetsPerChunk = 50,
		Created = 1772144078711
	};

	[Fact]
	public async Task ExportFindings_PostsEveryFilterAndIsAllowedWhenReadOnly()
	{
		var request = new WasFindingsExportRequest
		{
			NumAssets = 50,
			IncludeUnlicensed = true,
			Properties = ["finding_id", "url"],
			Filters = new WasFindingsExportFilters
			{
				AssetUuids = ["a1"],
				AssetName = "www.example.com",
				FirstFound = 1767225600,
				LastFound = 1767225601,
				LastFixed = 1767225602,
				IndexedAt = 1767225603,
				Since = 1767225604,
				Ipv4s = ["192.0.2.30"],
				PluginIds = [98000],
				Severity = ["high"],
				SeverityModificationTypes = ["RECASTED"],
				State = ["OPEN"],
				Owasp2010 = ["A1"],
				Owasp2013 = ["A2"],
				Owasp2017 = ["A3"],
				Owasp2021 = ["A4"],
				OwaspApi2019 = ["API1"],
				Cvss4BaseScore = new VulnerabilityExportScoreFilter { Eq = [9.5], Neq = [1.5] },
				EpssScore = new VulnerabilityExportScoreFilter { Gt = 0.5, Lt = 0.9 },
				VprScore = new VulnerabilityExportScoreFilter { Gte = 7, Lte = 10 }
			}
		};
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.WebAppScanning.Exports.ExportFindingsAsync(request, ct), "{}");
		call.ShouldBe(
			HttpMethod.Post,
			"/was/v1/export/vulns",
			body: """{"num_assets":50,"include_unlicensed":true,"properties":["finding_id","url"],"filters":{"asset_uuid":["a1"],"asset_name":"www.example.com","first_found":1767225600,"last_found":1767225601,"last_fixed":1767225602,"indexed_at":1767225603,"since":1767225604,"ipv4s":["192.0.2.30"],"plugin_ids":[98000],"severity":["high"],"severity_modification_type":["RECASTED"],"state":["OPEN"],"owasp_2010":["A1"],"owasp_2013":["A2"],"owasp_2017":["A3"],"owasp_2021":["A4"],"owasp_api_2019":["API1"],"cvss4_base_score":{"eq":[9.5],"neq":[1.5]},"epss_score":{"gt":0.5,"lt":0.9},"vpr_score":{"gte":7,"lte":10}}}""");

		var created = await ReadWhenReadOnlyAsync<TenableCloudClient, WasExportCreated>(
			(c, ct) => c.WebAppScanning.Exports.ExportFindingsAsync(new WasFindingsExportRequest(), ct), $$"""{"export_uuid": "{{ExportUuid}}"}""");
		created.ExportUuid.Should().Be(ExportUuid);
	}

	[Fact]
	public async Task List_ReadsJobs()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.WebAppScanning.Exports.ListAsync(ct), "{}");
		call.ShouldBe(HttpMethod.Get, "/was/v1/export/vulns/status");

		var jobs = await TestClient.ReadAsync<TenableCloudClient, WasExportJobList>((c, ct) => c.WebAppScanning.Exports.ListAsync(ct), $$"""{"exports": [{ {{JobJson}} }]}""");
		var job = jobs.Exports.Should().ContainSingle().Subject;
		job.Should().BeEquivalentTo(ExpectedJob(), o => o.Excluding(j => j.Filters));
		job.Filters!.Value.GetProperty("state")[0].GetString().Should().Be("OPEN");
	}

	[Fact]
	public async Task GetStatus_ReadsChunks()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.WebAppScanning.Exports.GetStatusAsync(ExportUuid, ct), "{}");
		call.ShouldBe(HttpMethod.Get, ExportPath + "/status");

		var status = await TestClient.ReadAsync<TenableCloudClient, WasExportStatus>(
			(c, ct) => c.WebAppScanning.Exports.GetStatusAsync(ExportUuid, ct),
			$$"""{ {{JobJson}}, "chunks_available": [1, 2], "chunks_failed": [3], "chunks_cancelled": [4], "properties": ["url"]}""");
		status.Should().BeEquivalentTo(ExpectedJob(), o => o.Excluding(s => s.Filters));
		status.ChunksAvailable.Should().Equal(1, 2);
		status.ChunksFailed.Should().Equal(3);
		status.ChunksCancelled.Should().Equal(4);
		status.Properties.Should().Equal("url");
	}

	[Fact]
	public async Task DownloadChunk_ReturnsTheChunk()
	{
		byte[] chunk = """[{"finding_id": "f1"}]"""u8.ToArray();
		var stub = new StubHandler();
		stub.EnqueueFile(chunk, "application/octet-stream", "chunk.json");
		using var client = TestClient.Create<TenableCloudClient>(stub);

		using var content = await client.WebAppScanning.Exports.DownloadChunkAsync(ExportUuid, 2, TestContext.Current.CancellationToken);

		(await content.ReadAsByteArrayAsync(TestContext.Current.CancellationToken)).Should().Equal(chunk);
		stub.Calls.Should().ContainSingle().Which.ShouldBe(HttpMethod.Get, ExportPath + "/chunks/2");
	}

	[Fact]
	public async Task Cancel_PostsAndIsRefusedWhenReadOnly()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.WebAppScanning.Exports.CancelAsync(ExportUuid, ct), """{"status": "CANCELLED"}""");
		call.ShouldBe(HttpMethod.Post, ExportPath + "/cancel");

		var result = await TestClient.ReadAsync<TenableCloudClient, WasExportCancellation>((c, ct) => c.WebAppScanning.Exports.CancelAsync(ExportUuid, ct), """{"status": "CANCELLED"}""");
		result.Status.Should().Be("CANCELLED");

		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.WebAppScanning.Exports.CancelAsync(ExportUuid, ct), "POST", ExportPath + "/cancel");
	}

	[Fact]
	public Task TooManyExports_RaisesApiException()
		=> TestClient.ShouldFailAsync<TenableCloudClient>(
			(c, ct) => c.WebAppScanning.Exports.ExportFindingsAsync(new WasFindingsExportRequest(), ct),
			HttpStatusCode.TooManyRequests,
			"""{"error": "Export limit reached"}""",
			"Export limit reached");
}
