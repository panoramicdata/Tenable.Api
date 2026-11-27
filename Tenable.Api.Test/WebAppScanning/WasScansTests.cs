using System.Net;
using Tenable.Api.Models;
using Tenable.Api.WebAppScanning.Models;
using static Tenable.Api.Test.Support.RecordedCallAssertions;
using static Tenable.Api.Test.WebAppScanning.WasTestData;

namespace Tenable.Api.Test.WebAppScanning;

public class WasScansTests
{
	private const string ScanPath = "/was/v2/scans/d1a6fca4-9e8a-4e3b-8c2b-1f2a3b4c5d6e";

	[Fact]
	public async Task Launch_PostsToConfiguration()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.WebAppScanning.Scans.LaunchAsync(ConfigId, ct), "{}");
		call.ShouldBe(HttpMethod.Post, "/was/v2/configs/8e1b7a5a-1d0b-4c39-9d6e-2b3f4a5c6d7e/scans");

		var launched = await TestClient.ReadAsync<TenableCloudClient, WasScanLaunched>((c, ct) => c.WebAppScanning.Scans.LaunchAsync(ConfigId, ct), """{"scan_id": "d1a6fca4"}""");
		launched.ScanId.Should().Be("d1a6fca4");
	}

	[Fact]
	public async Task Search_PostsFilterAndIsAllowedWhenReadOnly()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.WebAppScanning.Scans.SearchAsync(ConfigId, Paging, Filter(), ct), "{}");
		call.ShouldBe(HttpMethod.Post, "/was/v2/configs/8e1b7a5a-1d0b-4c39-9d6e-2b3f4a5c6d7e/scans/search", PagingQuery, FilterJson);

		var page = await ReadWhenReadOnlyAsync<TenableCloudClient, WasPage<WasScan>>(
			(c, ct) => c.WebAppScanning.Scans.SearchAsync(ConfigId, null, new WasFilter(), ct),
			$$"""{"pagination": {{PaginationJson}}, "items": [{{ScanJson}}]}""");
		page.Pagination.Should().BeEquivalentTo(ExpectedPagination);
		page.Items.Should().ContainSingle().Which.Should().BeEquivalentTo(ExpectedScan(), WithoutJsonElements);
		page.Items[0].Notes.Should().ContainSingle().Which.GetProperty("title").GetString().Should().Be("n");
	}

	[Fact]
	public async Task Get_ReadsScan()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.WebAppScanning.Scans.GetAsync(ScanId, ct), ScanJson);
		call.ShouldBe(HttpMethod.Get, ScanPath);

		var scan = await TestClient.ReadAsync<TenableCloudClient, WasScan>((c, ct) => c.WebAppScanning.Scans.GetAsync(ScanId, ct), ScanJson);
		scan.Should().BeEquivalentTo(ExpectedScan(), WithoutJsonElements);
	}

	[Fact]
	public async Task UpdateStatus_PatchesRequestedAction()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>(
			(c, ct) => c.WebAppScanning.Scans.UpdateStatusAsync(ScanId, new WasScanActionRequest { RequestedAction = WasScanAction.Pause }, ct), "{}");
		call.ShouldBe(HttpMethod.Patch, ScanPath, body: """{"requested_action":"pause"}""");

		var resume = await TestClient.CaptureAsync<TenableCloudClient>(
			(c, ct) => c.WebAppScanning.Scans.UpdateStatusAsync(ScanId, new WasScanActionRequest { RequestedAction = WasScanAction.Resume }, ct), "{}");
		resume.Body.Should().Be("""{"requested_action":"resume"}""");
		var stop = await TestClient.CaptureAsync<TenableCloudClient>(
			(c, ct) => c.WebAppScanning.Scans.UpdateStatusAsync(ScanId, new WasScanActionRequest { RequestedAction = WasScanAction.Stop }, ct), "{}");
		stop.Body.Should().Be("""{"requested_action":"stop"}""");
	}

	[Fact]
	public async Task Delete_DeletesScan()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.WebAppScanning.Scans.DeleteAsync(ScanId, ct), "{}");
		call.ShouldBe(HttpMethod.Delete, ScanPath);
	}

	[Fact]
	public async Task ListNotes_SendsPagingAndReadsNotes()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.WebAppScanning.Scans.ListNotesAsync(ScanId, Paging, ct), "{}");
		call.ShouldBe(HttpMethod.Get, ScanPath + "/notes", PagingQuery);

		const string json = """
			{"items": [{"scan_note_id": "66666666-7777-4888-8999-000000000000", "scan_id": "d1a6fca4-9e8a-4e3b-8c2b-1f2a3b4c5d6e",
			"created_at": "2026-11-01T10:05:00Z", "severity": "medium", "title": "Login failed", "message": "The login sequence did not complete"}]}
			""";
		var page = await TestClient.ReadAsync<TenableCloudClient, WasPage<WasScanNote>>((c, ct) => c.WebAppScanning.Scans.ListNotesAsync(ScanId, null, ct), json);
		page.Items.Should().ContainSingle().Which.Should().BeEquivalentTo(new WasScanNote
		{
			ScanNoteId = Guid.Parse("66666666-7777-4888-8999-000000000000"),
			ScanId = ScanId,
			CreatedAt = At(10, 5),
			Severity = "medium",
			Title = "Login failed",
			Message = "The login sequence did not complete"
		});
	}

	[Fact]
	public async Task SearchVulnerabilities_PostsFilterAndIsAllowedWhenReadOnly()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.WebAppScanning.Scans.SearchVulnerabilitiesAsync(ScanId, null, Filter(), ct), "{}");
		call.ShouldBe(HttpMethod.Post, ScanPath + "/vulnerabilities/search", body: FilterJson);

		var page = await ReadWhenReadOnlyAsync<TenableCloudClient, WasPage<WasVulnerability>>(
			(c, ct) => c.WebAppScanning.Scans.SearchVulnerabilitiesAsync(ScanId, Paging, new WasFilter(), ct),
			$$"""{"items": [{{VulnerabilityJson}}]}""");
		page.Items.Should().ContainSingle().Which.Should().BeEquivalentTo(ExpectedVulnerability());
	}

	[Fact]
	public async Task GenerateReport_PutsTheFormatAsContentType()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.WebAppScanning.Scans.GenerateReportAsync(ScanId, WasReportFormat.Pdf, ct), "{}");
		call.Method.Should().Be(HttpMethod.Put);
		call.Uri.AbsolutePath.Should().Be(ScanPath + "/report");
		call.ContentType.Should().Be("application/pdf");
		call.Body.Should().BeEmpty();
	}

	[Fact]
	public async Task DownloadReport_SendsTheFormatAndReturnsTheFile()
	{
		byte[] csv = "plugin_id,uri\n98000,https://www.example.com\n"u8.ToArray();
		var stub = new StubHandler();
		stub.EnqueueFile(csv, "text/csv", "report.csv");
		using var client = TestClient.Create<TenableCloudClient>(stub);

		using var content = await client.WebAppScanning.Scans.DownloadReportAsync(ScanId, WasReportFormat.Csv, TestContext.Current.CancellationToken);

		(await content.ReadAsByteArrayAsync(TestContext.Current.CancellationToken)).Should().Equal(csv);
		var call = stub.Calls.Should().ContainSingle().Subject;
		call.Method.Should().Be(HttpMethod.Get);
		call.Uri.AbsolutePath.Should().Be(ScanPath + "/report");
		call.ContentType.Should().Be("text/csv");
	}

	[Fact]
	public void ReportFormats_CarryTheirMediaTypes()
	{
		string?[] mediaTypes = [.. new[] { WasReportFormat.Json, WasReportFormat.Pdf, WasReportFormat.Csv, WasReportFormat.Html, WasReportFormat.Xml }
			.Select(f => f.Headers.ContentType?.MediaType)];

		mediaTypes.Should().Equal("application/json", "application/pdf", "text/csv", "text/html", "text/xml");
	}

	[Fact]
	public async Task DownloadDebugInfo_ReturnsTheFile()
	{
		byte[] zip = [0x50, 0x4B, 0x03, 0x04];
		var stub = new StubHandler();
		stub.EnqueueFile(zip, "application/octet-stream", "debug.zip");
		using var client = TestClient.Create<TenableCloudClient>(stub);

		using var content = await client.WebAppScanning.Scans.DownloadDebugInfoAsync(ScanId, TestContext.Current.CancellationToken);

		(await content.ReadAsByteArrayAsync(TestContext.Current.CancellationToken)).Should().Equal(zip);
		stub.Calls.Should().ContainSingle().Which.ShouldBe(HttpMethod.Get, "/api/v3/export/d1a6fca4-9e8a-4e3b-8c2b-1f2a3b4c5d6e");
	}

	[Fact]
	public async Task Import_PostsTheFileAsFiledata()
	{
		byte[] json = """{"scan": {}}"""u8.ToArray();
		var call = await TestClient.CaptureAsync<TenableCloudClient>(
			(c, ct) => c.WebAppScanning.Scans.ImportAsync(new WasScanImportRequest { FileData = new TenableFile("scan.json", json, "application/json") }, ct), "{}");
		call.Method.Should().Be(HttpMethod.Post);
		call.Uri.AbsolutePath.Should().Be("/api/v3/was/import");
		call.Parts.Should().ContainSingle().Which.Should().BeEquivalentTo(new RecordedPart("Filedata", "scan.json", "application/json", json));
	}

	[Fact]
	public async Task Writes_AreRefusedWhenReadOnly()
	{
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.WebAppScanning.Scans.LaunchAsync(ConfigId, ct), "POST", "was/v2/configs/8e1b7a5a-1d0b-4c39-9d6e-2b3f4a5c6d7e/scans");
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>(
			(c, ct) => c.WebAppScanning.Scans.UpdateStatusAsync(ScanId, new WasScanActionRequest { RequestedAction = WasScanAction.Stop }, ct), "PATCH", ScanPath);
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.WebAppScanning.Scans.DeleteAsync(ScanId, ct), "DELETE", ScanPath);
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.WebAppScanning.Scans.GenerateReportAsync(ScanId, WasReportFormat.Json, ct), "PUT", ScanPath + "/report");
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>(
			(c, ct) => c.WebAppScanning.Scans.ImportAsync(new WasScanImportRequest { FileData = new TenableFile("scan.json", Array.Empty<byte>()) }, ct), "POST", "api/v3/was/import");
	}

	[Fact]
	public Task ReportNotReady_RaisesApiException()
		=> TestClient.ShouldFailAsync<TenableCloudClient>(
			(c, ct) => c.WebAppScanning.Scans.DownloadReportAsync(ScanId, WasReportFormat.Html, ct),
			HttpStatusCode.NotFound,
			"""{"error": "Report not found"}""",
			"Report not found");
}
