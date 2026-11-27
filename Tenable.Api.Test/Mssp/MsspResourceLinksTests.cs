using System.Net;
using Tenable.Api.Mssp.Models;
using static Tenable.Api.Test.Support.RecordedCallAssertions;

namespace Tenable.Api.Test.Mssp;

public class MsspResourceLinksTests
{
	private static readonly Guid AccountId = Guid.Parse("b11d8e1d-653d-468d-8ee8-7ee7f5a1c597");

	private const string AccountLinksPath = "/mssp/resourcelink/account/b11d8e1d-653d-468d-8ee8-7ee7f5a1c597";

	private static readonly ResourceLink[] Links = [new ResourceLink { Name = "Runbook", Url = "https://example.com/runbook" }];

	[Fact]
	public async Task List_ReadsLinks()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Mssp.ResourceLinks.ListAsync(AccountId, ct), "{}");
		call.ShouldBe(HttpMethod.Get, AccountLinksPath);

		var links = await TestClient.ReadAsync<TenableCloudClient, AccountResourceLinks>(
			(c, ct) => c.Mssp.ResourceLinks.ListAsync(AccountId, ct),
			"""{"container_uuid": "b11d8e1d-653d-468d-8ee8-7ee7f5a1c597", "resource_links": [{"name": "Runbook", "url": "https://example.com/runbook"}]}""");
		links.Should().BeEquivalentTo(new AccountResourceLinks { ContainerUuid = AccountId, ResourceLinks = Links });
	}

	[Fact]
	public async Task Set_PostsArrayAndReadsOutcome()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Mssp.ResourceLinks.SetAsync(AccountId, Links, ct), "{}");
		call.ShouldBe(HttpMethod.Post, AccountLinksPath, body: """[{"name":"Runbook","url":"https://example.com/runbook"}]""");

		const string json = """{"container_uuid": "b11d8e1d-653d-468d-8ee8-7ee7f5a1c597", "message": {"code": "MSSP_1001", "message": "Successfully modified resource links"}}""";
		var result = await TestClient.ReadAsync<TenableCloudClient, ResourceLinkUpdate>((c, ct) => c.Mssp.ResourceLinks.SetAsync(AccountId, Links, ct), json);
		result.Should().BeEquivalentTo(new ResourceLinkUpdate
		{
			ContainerUuid = AccountId,
			Message = new ResourceLinkMessage { Code = "MSSP_1001", Message = "Successfully modified resource links" }
		});
	}

	[Fact]
	public async Task AddBulk_PostsContainersAndLinks()
	{
		var request = new ResourceLinkBulkRequest
		{
			ParentContainerUuid = Guid.Parse("4368d507-92e1-4069-addf-0e7795569762"),
			ContainerUuids = ["b11d8e1d-653d-468d-8ee8-7ee7f5a1c597"],
			ResourceLinks = Links
		};
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Mssp.ResourceLinks.AddBulkAsync(request, ct), """{"status": "SUCCESS"}""");
		call.ShouldBe(
			HttpMethod.Post,
			"/mssp/resourcelink/addBulk",
			body: """{"parent_container_uuid":"4368d507-92e1-4069-addf-0e7795569762","container_uuid_list":["b11d8e1d-653d-468d-8ee8-7ee7f5a1c597"],"resource_links":[{"name":"Runbook","url":"https://example.com/runbook"}]}""");

		var status = await TestClient.ReadAsync<TenableCloudClient, BulkStatus>((c, ct) => c.Mssp.ResourceLinks.AddBulkAsync(request, ct), """{"status": "SUCCESS"}""");
		status.Status.Should().Be("SUCCESS");
	}

	[Fact]
	public async Task Writes_AreRefusedWhenReadOnly()
	{
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.Mssp.ResourceLinks.SetAsync(AccountId, Links, ct), "POST", AccountLinksPath);
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>(
			(c, ct) => c.Mssp.ResourceLinks.AddBulkAsync(new ResourceLinkBulkRequest { ContainerUuids = [], ResourceLinks = [] }, ct), "POST", "mssp/resourcelink/addBulk");
	}

	[Fact]
	public Task NotFound_RaisesApiException()
		=> TestClient.ShouldFailAsync<TenableCloudClient>(
			(c, ct) => c.Mssp.ResourceLinks.ListAsync(AccountId, ct),
			HttpStatusCode.NotFound,
			"""{"message": "Account not found"}""",
			"Account not found");
}
