using System.Net;
using System.Text;
using Tenable.Api.Enclave.Models;
using static Tenable.Api.Test.Support.EnclaveContainerSecurityTestKit;

namespace Tenable.Api.Test.Enclave;

public class EnclaveScannersTests
{
	private const string ScannerId = "0d1e2f3a-0000-4000-8000-000000000003";

	private const string ScannerJson = $$"""
		{"scanner_id": "{{ScannerId}}", "user_id": "u-1", "name": "Registry scanner", "description": "Scans Harbor",
		 "cluster_name": "prod", "scanner_type": "DEPLOYMENT_ASSESSMENT_SCANNER", "ip_address": "192.0.2.10", "platform": "LINUX_AMD64",
		 "status": "online", "connection_status": "Online", "version": "1.4.0", "token": "fake-scanner-token",
		 "expiration_date": "2027-11-01T00:00:00Z", "created_at": "2026-11-01T00:00:00Z", "updated_at": "2026-11-02T00:00:00Z",
		 "last_seen": "2026-11-03T00:00:00Z", "deleted": false}
		""";

	[Fact]
	public async Task Search_PostsFieldsAndReadsScanners()
	{
		var request = new SearchRequest { Fields = ["name"], Limit = 10, Sort = [new QuerySort { Property = "name", Order = SortOrder.Ascending }] };
		var call = await TestClient.CaptureAsync<TenableEnclaveClient>((c, ct) => c.Scanners.SearchAsync(request, ct), Page(ScannerJson));
		call.ShouldBe(HttpMethod.Post, Prefix + "scanners/search", body: """{"fields":["name"],"limit":10,"sort":[{"property":"name","order":"asc"}]}""");

		var page = await ReadWhenReadOnlyAsync<TenableEnclaveClient, SearchPage<ContainerScanner>>((c, ct) => c.Scanners.SearchAsync(request, ct), Page(ScannerJson));
		page.ShouldHaveEnclavePagination();
		page.Items.Should().ContainSingle().Which.Should().BeEquivalentTo(new ContainerScanner
		{
			ScannerId = ScannerId,
			UserId = "u-1",
			Name = "Registry scanner",
			Description = "Scans Harbor",
			ClusterName = "prod",
			ScannerType = ContainerScannerType.DeploymentAssessmentScanner,
			IpAddress = "192.0.2.10",
			Platform = "LINUX_AMD64",
			Status = "online",
			ConnectionStatus = "Online",
			Version = "1.4.0",
			Token = "fake-scanner-token",
			ExpirationDate = new DateTimeOffset(2027, 11, 1, 0, 0, 0, TimeSpan.Zero),
			CreatedAt = new DateTimeOffset(2026, 11, 1, 0, 0, 0, TimeSpan.Zero),
			UpdatedAt = new DateTimeOffset(2026, 11, 2, 0, 0, 0, TimeSpan.Zero),
			LastSeen = new DateTimeOffset(2026, 11, 3, 0, 0, 0, TimeSpan.Zero),
			Deleted = false
		});
	}

	[Fact]
	public async Task Create_PostsScanner()
	{
		var request = new ContainerScannerCreateRequest { Name = "Registry scanner", ClusterName = "prod", ScannerType = ContainerScannerType.ConsecScanner, Description = "Scans Harbor", Platform = "LINUX_ARM64" };
		var call = await TestClient.CaptureAsync<TenableEnclaveClient>((c, ct) => c.Scanners.CreateAsync(request, ct), ScannerJson);
		call.ShouldBe(HttpMethod.Post, Prefix + "scanners", body: """{"name":"Registry scanner","cluster_name":"prod","scanner_type":"CONSEC_SCANNER","description":"Scans Harbor","platform":"LINUX_ARM64"}""");

		var scanner = await TestClient.ReadAsync<TenableEnclaveClient, ContainerScanner>((c, ct) => c.Scanners.CreateAsync(new ContainerScannerCreateRequest { Name = "x" }, ct), ScannerJson);
		scanner.Token.Should().Be("fake-scanner-token");
	}

	[Fact]
	public async Task Update_PatchesScanner()
	{
		var request = new ContainerScannerUpdateRequest { Name = "Renamed", Description = "d", UpdateExpiration = true, UpdateVersion = false };
		var call = await TestClient.CaptureAsync<TenableEnclaveClient>((c, ct) => c.Scanners.UpdateAsync(ScannerId, request, ct), ScannerJson);
		call.ShouldBe(HttpMethod.Patch, Prefix + "scanners/" + ScannerId, body: """{"name":"Renamed","description":"d","update_expiration":true,"update_version":false}""");
	}

	[Fact]
	public async Task Delete_DeletesScanner()
	{
		var call = await TestClient.CaptureAsync<TenableEnclaveClient>((c, ct) => c.Scanners.DeleteAsync(ScannerId, ct), "");
		call.ShouldBe(HttpMethod.Delete, Prefix + "scanners/" + ScannerId);
	}

	[Fact]
	public async Task Download_ReturnsInstaller()
	{
		var stub = new StubHandler();
		stub.EnqueueFile(Encoding.UTF8.GetBytes("binary"), "application/octet-stream", "scanner.tar.gz");
		using var client = TestClient.Create<TenableEnclaveClient>(stub, o => o.IsReadOnly = true);
		using var content = await client.Scanners.DownloadAsync(ScannerId, TestContext.Current.CancellationToken);

		(await content.ReadAsStringAsync(TestContext.Current.CancellationToken)).Should().Be("binary");
		stub.Calls.Should().ContainSingle().Which.ShouldBe(HttpMethod.Get, Prefix + "scanners/" + ScannerId + "/download");
	}

	[Fact]
	public async Task ListJobs_ReadsScanIds()
	{
		const string Response = """{"scan_ids": ["7b8c9d0e-0000-4000-8000-000000000004"]}""";
		var call = await TestClient.CaptureAsync<TenableEnclaveClient>((c, ct) => c.Scanners.ListJobsAsync(ScannerId, ct), Response);
		call.ShouldBe(HttpMethod.Get, Prefix + "scanJobs/" + ScannerId);

		var jobs = await TestClient.ReadAsync<TenableEnclaveClient, ScannerJobs>((c, ct) => c.Scanners.ListJobsAsync(ScannerId, ct), Response);
		jobs.ScanIds.Should().Equal("7b8c9d0e-0000-4000-8000-000000000004");
	}

	[Fact]
	public async Task Writes_AreRefusedWhenReadOnly()
	{
		await ShouldBeRefusedWhenReadOnlyAsync<TenableEnclaveClient>((c, ct) => c.Scanners.CreateAsync(new ContainerScannerCreateRequest { Name = "x" }, ct), "POST", Prefix + "scanners");
		await ShouldBeRefusedWhenReadOnlyAsync<TenableEnclaveClient>((c, ct) => c.Scanners.UpdateAsync(ScannerId, new ContainerScannerUpdateRequest(), ct), "PATCH", Prefix + "scanners/" + ScannerId);
		await ShouldBeRefusedWhenReadOnlyAsync<TenableEnclaveClient>((c, ct) => c.Scanners.DeleteAsync(ScannerId, ct), "DELETE", Prefix + "scanners/" + ScannerId);
	}

	[Fact]
	public Task NotFound_RaisesApiException()
		=> TestClient.ShouldFailAsync<TenableEnclaveClient>(
			(c, ct) => c.Scanners.DeleteAsync("missing", ct),
			HttpStatusCode.NotFound,
			"""{"message": "Scanner not found"}""",
			"Scanner not found");
}
