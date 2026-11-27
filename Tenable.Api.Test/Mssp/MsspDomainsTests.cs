using System.Net;
using Tenable.Api.Mssp.Models;
using static Tenable.Api.Test.Support.RecordedCallAssertions;

namespace Tenable.Api.Test.Mssp;

public class MsspDomainsTests
{
	private static readonly Guid ContainerId = Guid.Parse("3ee227ef-59bb-453e-a6b9-3afe81ac888d");

	private const string AccountDomainsPath = "/mssp/domains/account/3ee227ef-59bb-453e-a6b9-3afe81ac888d";

	private const string ContainerJson = """{"container_uuid": "3ee227ef-59bb-453e-a6b9-3afe81ac888d", "domains": ["example.com", "example.org"], "message": "Success"}""";

	private static readonly ContainerDomains ExpectedContainer = new() { ContainerUuid = ContainerId, Domains = ["example.com", "example.org"], Message = "Success" };

	[Fact]
	public async Task List_ReadsBothDocumentedLists()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Mssp.Domains.ListAsync(ct), "{}");
		call.ShouldBe(HttpMethod.Get, "/mssp/domains");

		var list = await TestClient.ReadAsync<TenableCloudClient, ContainerDomainList>((c, ct) => c.Mssp.Domains.ListAsync(ct), $$"""{"domain_list": [{{ContainerJson}}], "domains_list": [{{ContainerJson}}]}""");
		list.DomainList.Should().ContainSingle().Which.Should().BeEquivalentTo(ExpectedContainer);
		list.DomainsList.Should().ContainSingle().Which.Should().BeEquivalentTo(ExpectedContainer);
	}

	[Fact]
	public async Task Add_PostsDomainAndActivationCode()
	{
		var request = new DomainAddRequest { ContainerUuid = ContainerId, DomainName = "example.org", ActivationCode = "123456" };
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Mssp.Domains.AddAsync(request, ct), ContainerJson);
		call.ShouldBe(HttpMethod.Post, "/mssp/domains", body: """{"container_uuid":"3ee227ef-59bb-453e-a6b9-3afe81ac888d","domain_name":"example.org","activation_code":"123456"}""");

		var result = await TestClient.ReadAsync<TenableCloudClient, ContainerDomains>((c, ct) => c.Mssp.Domains.AddAsync(request, ct), ContainerJson);
		result.Should().BeEquivalentTo(ExpectedContainer);
	}

	[Fact]
	public async Task Get_ReadsDomainDetails()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Mssp.Domains.GetAsync(ContainerId, ct), "{}");
		call.ShouldBe(HttpMethod.Get, AccountDomainsPath);

		const string json = """
			{"container_uuid": "3ee227ef-59bb-453e-a6b9-3afe81ac888d", "domains": [{"host_name": "www", "domain_name": "example2.com",
			"status": "ACTIVATION_PENDING", "type": "SECONDARY", "date_added": 1769731824, "user_name": "owner@example.com"}]}
			""";
		var details = await TestClient.ReadAsync<TenableCloudClient, AccountDomainDetails>((c, ct) => c.Mssp.Domains.GetAsync(ContainerId, ct), json);
		details.Should().BeEquivalentTo(new AccountDomainDetails
		{
			ContainerUuid = ContainerId,
			Domains =
			[
				new DomainDetail
				{
					HostName = "www",
					DomainName = "example2.com",
					Status = "ACTIVATION_PENDING",
					Type = "SECONDARY",
					DateAdded = DateTimeOffset.FromUnixTimeSeconds(1769731824),
					UserName = "owner@example.com"
				}
			]
		});
	}

	[Fact]
	public async Task Update_PutsStatusAndType()
	{
		var request = new DomainUpdateRequest { DomainName = "example2.com", Status = DomainStatus.Disabled, Type = DomainType.Secondary };
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Mssp.Domains.UpdateAsync(ContainerId, request, ct), "{}");
		call.ShouldBe(HttpMethod.Put, AccountDomainsPath, body: """{"domain_name":"example2.com","status":"DISABLED","type":"SECONDARY"}""");

		var activate = await TestClient.CaptureAsync<TenableCloudClient>(
			(c, ct) => c.Mssp.Domains.UpdateAsync(ContainerId, new DomainUpdateRequest { Status = DomainStatus.Active, Type = DomainType.Primary }, ct),
			"{}");
		activate.Body.Should().Be("""{"status":"ACTIVE","type":"PRIMARY"}""");
	}

	[Fact]
	public async Task SendActivationCode_PostsDomainAndReadsMessage()
	{
		var request = new DomainVerificationRequest { ContainerUuid = ContainerId, DomainName = "example.org", HostName = "user", IsResend = true };
		const string response = """{"message": "Activation Code has been sent to the user@example.org"}""";
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Mssp.Domains.SendActivationCodeAsync(request, ct), response);
		call.ShouldBe(
			HttpMethod.Post,
			"/mssp/domains/verifyDomain",
			body: """{"container_uuid":"3ee227ef-59bb-453e-a6b9-3afe81ac888d","domain_name":"example.org","host_name":"user","is_resend":true}""");

		var result = await TestClient.ReadAsync<TenableCloudClient, MessageResult>((c, ct) => c.Mssp.Domains.SendActivationCodeAsync(request, ct), response);
		result.Message.Should().Be("Activation Code has been sent to the user@example.org");
	}

	[Fact]
	public async Task Writes_AreRefusedWhenReadOnly()
	{
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>(
			(c, ct) => c.Mssp.Domains.AddAsync(new DomainAddRequest { ContainerUuid = ContainerId, DomainName = "x", ActivationCode = "1" }, ct), "POST", "mssp/domains");
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>(
			(c, ct) => c.Mssp.Domains.UpdateAsync(ContainerId, new DomainUpdateRequest(), ct), "PUT", AccountDomainsPath);
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>(
			(c, ct) => c.Mssp.Domains.SendActivationCodeAsync(new DomainVerificationRequest { ContainerUuid = ContainerId, DomainName = "x", HostName = "y" }, ct), "POST", "mssp/domains/verifyDomain");
	}

	[Fact]
	public Task Conflict_RaisesApiException()
		=> TestClient.ShouldFailAsync<TenableCloudClient>(
			(c, ct) => c.Mssp.Domains.AddAsync(new DomainAddRequest { ContainerUuid = ContainerId, DomainName = "gmail.com", ActivationCode = "1" }, ct),
			HttpStatusCode.BadRequest,
			"""{"message": "Domains from free email providers are not allowed"}""",
			"Domains from free email providers are not allowed");
}
