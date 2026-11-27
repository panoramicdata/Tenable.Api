using System.Net;
using Tenable.Api.PciAsv.Models;
using static Tenable.Api.Test.Support.RecordedCallAssertions;

namespace Tenable.Api.Test.PciAsv;

public class PciAsvScansTests
{
	[Fact]
	public async Task List_SendsPagingAndReadsScans()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.PciAsv.Scans.ListAsync(new PciAsvListOptions { Sort = "name:asc", Limit = 200, Offset = 0 }, ct), """{"scans": []}""");
		call.ShouldBe(HttpMethod.Get, "/pci-asv/scans/list", "?sort=name%3Aasc&limit=200&offset=0");

		const string json = """
			{"pagination": {"total": 2, "offset": 0, "limit": 200, "sort": [{"name": "name", "order": "asc"}]}, "scans": [{
				"asset_count": 4, "updated_at": "2026-01-13T08:30:03Z", "name": "PCI Scan Example 1", "cde.uuid": "2a26c398-d61f-4f0f-8aea-bce410a64818",
				"started_at": "2026-01-13T05:30:12Z", "scan_type": "nessus", "failure_count": 68, "import_status": "complete", "vulnerability_count": 229,
				"uuid": "1ad20a81-5dbf-4749-9173-62ba398c0646", "ended_at": "2026-01-13T05:50:03Z", "status": 99.5}]}
			""";
		var list = await TestClient.ReadAsync<TenableCloudClient, PciScanList>((c, ct) => c.PciAsv.Scans.ListAsync(null, ct), json);
		list.Pagination!.Sort.Should().ContainSingle().Which.Order.Should().Be("asc");
		list.Scans.Should().ContainSingle().Which.Should().BeEquivalentTo(new PciScan
		{
			AssetCount = 4,
			UpdatedAt = new DateTimeOffset(2026, 1, 13, 8, 30, 3, TimeSpan.Zero),
			Name = "PCI Scan Example 1",
			CdeUuid = Guid.Parse("2a26c398-d61f-4f0f-8aea-bce410a64818"),
			StartedAt = new DateTimeOffset(2026, 1, 13, 5, 30, 12, TimeSpan.Zero),
			ScanType = "nessus",
			FailureCount = 68,
			ImportStatus = "complete",
			VulnerabilityCount = 229,
			Uuid = Guid.Parse("1ad20a81-5dbf-4749-9173-62ba398c0646"),
			EndedAt = new DateTimeOffset(2026, 1, 13, 5, 50, 3, TimeSpan.Zero),
			Status = 99.5
		});
	}

	[Fact]
	public Task Unauthorized_RaisesApiException()
		=> TestClient.ShouldFailAsync<TenableCloudClient>(
			(c, ct) => c.PciAsv.Scans.ListAsync(null, ct),
			HttpStatusCode.Unauthorized,
			"""{"statusCode": 401, "error": "Unauthorized", "message": "Invalid Credentials"}""",
			"Invalid Credentials");

	[Fact]
	public void Groups_AreCreatedOnceAndReused()
	{
		using var client = TestClient.Create<TenableCloudClient>(new StubHandler());

		client.PciAsv.Should().BeSameAs(client.PciAsv);
		client.PciAsv.Attestations.Should().BeSameAs(client.PciAsv.Attestations);
		client.PciAsv.Scans.Should().BeSameAs(client.PciAsv.Scans);
	}
}
