using System.Net;
using Tenable.Api.WebAppScanning.Models;
using static Tenable.Api.Test.Support.RecordedCallAssertions;
using static Tenable.Api.Test.WebAppScanning.WasTestData;

namespace Tenable.Api.Test.WebAppScanning;

public class WasVulnerabilitiesTests
{
	private static readonly Guid VulnId = Guid.Parse("44444444-5555-4666-8777-888888888888");

	[Fact]
	public async Task Search_PostsFilterAndIsAllowedWhenReadOnly()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.WebAppScanning.Vulnerabilities.SearchAsync(Paging, Filter(), ct), "{}");
		call.ShouldBe(HttpMethod.Post, "/was/v2/vulnerabilities/search", PagingQuery, FilterJson);

		var page = await ReadWhenReadOnlyAsync<TenableCloudClient, WasPage<WasVulnerability>>(
			(c, ct) => c.WebAppScanning.Vulnerabilities.SearchAsync(null, new WasFilter { Or = [new WasFilter { Field = "plugin_id", Operator = "eq", Value = "98000" }] }, ct),
			$$"""{"pagination": {{PaginationJson}}, "items": [{{VulnerabilityJson}}]}""");
		page.Pagination.Should().BeEquivalentTo(ExpectedPagination);
		page.Items.Should().ContainSingle().Which.Should().BeEquivalentTo(ExpectedVulnerability());
	}

	[Fact]
	public async Task Search_WithOneCondition_SendsIt()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>(
			(c, ct) => c.WebAppScanning.Vulnerabilities.SearchAsync(null, new WasFilter { Or = [new WasFilter { Field = "plugin_id", Operator = "eq", Value = "98000" }] }, ct), "{}");
		call.Body.Should().Be("""{"OR":[{"field":"plugin_id","operator":"eq","value":"98000"}]}""");
	}

	[Fact]
	public async Task Get_ReadsVulnerability()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.WebAppScanning.Vulnerabilities.GetAsync(VulnId, ct), "{}");
		call.ShouldBe(HttpMethod.Get, "/was/v2/vulnerabilities/44444444-5555-4666-8777-888888888888");

		var vulnerability = await TestClient.ReadAsync<TenableCloudClient, WasVulnerability>((c, ct) => c.WebAppScanning.Vulnerabilities.GetAsync(VulnId, ct), VulnerabilityJson);
		vulnerability.Should().BeEquivalentTo(ExpectedVulnerability());
	}

	[Fact]
	public async Task DownloadAttachment_ReturnsTheFile()
	{
		byte[] text = "HTTP/1.1 200 OK\r\n"u8.ToArray();
		var stub = new StubHandler();
		stub.EnqueueFile(text, "text/plain", "proof.txt");
		using var client = TestClient.Create<TenableCloudClient>(stub);

		using var content = await client.WebAppScanning.Vulnerabilities.DownloadAttachmentAsync(Guid.Parse("55555555-6666-4777-8888-999999999999"), TestContext.Current.CancellationToken);

		(await content.ReadAsByteArrayAsync(TestContext.Current.CancellationToken)).Should().Equal(text);
		stub.Calls.Should().ContainSingle().Which.ShouldBe(HttpMethod.Get, "/was/v2/attachments/55555555-6666-4777-8888-999999999999");
	}

	[Fact]
	public Task NotFound_RaisesApiException()
		=> TestClient.ShouldFailAsync<TenableCloudClient>(
			(c, ct) => c.WebAppScanning.Vulnerabilities.GetAsync(VulnId, ct),
			HttpStatusCode.NotFound,
			"""{"error": "Vulnerability not found"}""",
			"Vulnerability not found");
}
