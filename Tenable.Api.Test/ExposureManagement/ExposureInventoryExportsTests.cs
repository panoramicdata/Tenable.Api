using System.Net;
using Tenable.Api.ExposureManagement.Models;
using static Tenable.Api.Test.Support.RecordedCallAssertions;

namespace Tenable.Api.Test.ExposureManagement;

public class ExposureInventoryExportsTests
{
	private static readonly Guid ExportId = Guid.Parse("f69b502b-f9eb-4e17-aaa8-2f68df54fc7d");

	private const string CreatedJson = """{"export_id": "f69b502b-f9eb-4e17-aaa8-2f68df54fc7d"}""";

	private const string JobsJson = """
		{"exports": [{"export_id": "f69b502b-f9eb-4e17-aaa8-2f68df54fc7d", "submitted_at": "2026-11-01T10:00:00Z", "last_refreshed_at": "2026-11-01T10:05:00Z",
		"status": "FINISHED", "export_type": "assets"}]}
		""";

	private static readonly InventoryExportOptions Options = new()
	{
		Properties = "asset_id,asset_name",
		UseReadableName = true,
		MaxChunkFileSize = 1048576,
		Sort = "asset_name:asc",
		FileFormat = ExportFileFormat.Csv,
		Compress = true
	};

	private const string OptionsQuery = "?properties=asset_id%2Casset_name&use_readable_name=true&max_chunk_file_size=1048576&sort=asset_name%3Aasc&file_format=CSV&compress=true";

	[Fact]
	public async Task ExportAssets_SendsOptionsAndIsAllowedWhenReadOnly()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.ExposureManagement.InventoryExports.ExportAssetsAsync(Options, ExposureInventoryTests.Search(), ct), CreatedJson);
		call.ShouldBe(HttpMethod.Post, "/api/v1/t1/inventory/export/assets", OptionsQuery, ExposureInventoryTests.SearchJson);

		var created = await ReadWhenReadOnlyAsync<TenableCloudClient, ExportCreated>(
			(c, ct) => c.ExposureManagement.InventoryExports.ExportAssetsAsync(null, new InventorySearchRequest(), ct), CreatedJson);
		created.ExportId.Should().Be(ExportId);
	}

	[Fact]
	public async Task ExportFindings_SendsOptionsAndIsAllowedWhenReadOnly()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.ExposureManagement.InventoryExports.ExportFindingsAsync(null, new InventorySearchRequest(), ct), CreatedJson);
		call.ShouldBe(HttpMethod.Post, "/api/v1/t1/inventory/export/findings", body: "{}");

		var created = await ReadWhenReadOnlyAsync<TenableCloudClient, ExportCreated>(
			(c, ct) => c.ExposureManagement.InventoryExports.ExportFindingsAsync(Options, ExposureInventoryTests.Search(), ct), CreatedJson);
		created.ExportId.Should().Be(ExportId);
	}

	[Fact]
	public async Task ListAssetExports_SendsStatusAndReadsJobs()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>(
			(c, ct) => c.ExposureManagement.InventoryExports.ListAssetExportsAsync(new InventoryExportJobOptions { Status = "FINISHED", Limit = 5 }, ct), "{}");
		call.ShouldBe(HttpMethod.Get, "/api/v1/t1/inventory/export/assets/status", "?status=FINISHED&limit=5");

		var jobs = await TestClient.ReadAsync<TenableCloudClient, InventoryExportJobList>((c, ct) => c.ExposureManagement.InventoryExports.ListAssetExportsAsync(null, ct), JobsJson);
		jobs.Exports.Should().ContainSingle().Which.Should().BeEquivalentTo(new InventoryExportJob
		{
			ExportId = ExportId,
			SubmittedAt = new DateTimeOffset(2026, 11, 1, 10, 0, 0, TimeSpan.Zero),
			LastRefreshedAt = new DateTimeOffset(2026, 11, 1, 10, 5, 0, TimeSpan.Zero),
			Status = "FINISHED",
			ExportType = "assets"
		});
	}

	[Fact]
	public async Task ListFindingExports_SendsNoQueryWithoutOptions()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.ExposureManagement.InventoryExports.ListFindingExportsAsync(null, ct), JobsJson);
		call.ShouldBe(HttpMethod.Get, "/api/v1/t1/inventory/export/findings/status");
	}

	[Fact]
	public async Task GetStatus_ReadsChunks()
	{
		const string json = """{"export_id": "f69b502b-f9eb-4e17-aaa8-2f68df54fc7d", "status": "PROCESSING", "submitted_at": "2026-11-01T10:00:00Z", "last_refreshed_at": "2026-11-01T10:01:00Z", "chunks_available": [1, 2]}""";
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.ExposureManagement.InventoryExports.GetStatusAsync(ExportId, ct), json);
		call.ShouldBe(HttpMethod.Get, "/api/v1/t1/inventory/export/f69b502b-f9eb-4e17-aaa8-2f68df54fc7d/status");

		var status = await TestClient.ReadAsync<TenableCloudClient, InventoryExportStatus>((c, ct) => c.ExposureManagement.InventoryExports.GetStatusAsync(ExportId, ct), json);
		status.Should().BeEquivalentTo(new InventoryExportStatus
		{
			ExportId = ExportId,
			Status = "PROCESSING",
			SubmittedAt = new DateTimeOffset(2026, 11, 1, 10, 0, 0, TimeSpan.Zero),
			LastRefreshedAt = new DateTimeOffset(2026, 11, 1, 10, 1, 0, TimeSpan.Zero),
			ChunksAvailable = [1, 2]
		});
	}

	[Fact]
	public async Task DownloadChunk_ReturnsTheChunk()
	{
		byte[] chunk = """[{"asset_id": "a1", "asset_name": "host01"}]"""u8.ToArray();
		var stub = new StubHandler();
		stub.EnqueueFile(chunk, "application/octet-stream", "chunk-1.json");
		using var client = TestClient.Create<TenableCloudClient>(stub);

		using var content = await client.ExposureManagement.InventoryExports.DownloadChunkAsync(ExportId, 1, TestContext.Current.CancellationToken);

		(await content.ReadAsByteArrayAsync(TestContext.Current.CancellationToken)).Should().Equal(chunk);
		stub.Calls.Should().ContainSingle().Which.ShouldBe(HttpMethod.Get, "/api/v1/t1/inventory/export/f69b502b-f9eb-4e17-aaa8-2f68df54fc7d/download/1");
	}

	[Fact]
	public Task TooManyRequests_RaisesApiException()
		=> TestClient.ShouldFailAsync<TenableCloudClient>(
			(c, ct) => c.ExposureManagement.InventoryExports.ExportAssetsAsync(null, new InventorySearchRequest(), ct),
			HttpStatusCode.Conflict,
			"""{"message": "Too many exports are running"}""",
			"Too many exports are running");
}
