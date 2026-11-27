using Tenable.Api.Asm.Models;
using static Tenable.Api.Test.Support.AsmKeysTestKit;
using static Tenable.Api.Test.Support.RecordedCallAssertions;

namespace Tenable.Api.Test.Asm;

public class AsmAzureKeysTests
{
	[Fact]
	public Task List_ReadsKeys()
		=> KeyListShouldReadKeysAsync((c, ct) => c.AzureKeys.ListAsync(ct), "/api/1.0/business/azure-keys");

	[Fact]
	public Task Create_PostsSecret()
		=> KeyCreateShouldPostAsync(
			(c, ct) => c.AzureKeys.CreateAsync(new AzureKeyCreateRequest { Name = "Prod", TenantId = "t1", ClientId = "c1", ClientSecret = "fake-secret" }, ct),
			"/api/1.0/business/azure-keys",
			"""{"client_secret":"fake-secret","tenant_id":"t1","client_id":"c1","name":"Prod"}""");

	[Fact]
	public Task CreateKeyless_PostsTenantAndClient()
		=> KeyCreateShouldPostAsync(
			(c, ct) => c.AzureKeys.CreateKeylessAsync(new AzureKeylessKeyCreateRequest { Name = "Prod", TenantId = "t1", ClientId = "c1" }, ct),
			"/api/1.0/business/azure-keys/keyless",
			"""{"tenant_id":"t1","client_id":"c1","name":"Prod"}""");

	[Fact]
	public async Task GetIdentity_ReadsIdentity()
	{
		const string Response = """{"identity_id": "eu-west-1:0000-1111"}""";
		var call = await TestClient.CaptureAsync<TenableAsmClient>((c, ct) => c.AzureKeys.GetIdentityAsync(ct), Response);
		call.ShouldBe(HttpMethod.Get, "/api/1.0/business/azure-keys/identity-id");

		var identity = await ReadWhenReadOnlyAsync<TenableAsmClient, AzureIdentity>((c, ct) => c.AzureKeys.GetIdentityAsync(ct), Response);
		identity.IdentityId.Should().Be("eu-west-1:0000-1111");
	}

	[Fact]
	public Task Update_PostsName()
		=> KeyUpdateShouldPostNameAsync((c, request, ct) => c.AzureKeys.UpdateAsync(3, request, ct), "/api/1.0/business/azure-keys/3");

	[Fact]
	public Task Delete_SendsDelete()
		=> KeyDeleteShouldSendDeleteAsync((c, ct) => c.AzureKeys.DeleteAsync(3, ct), "/api/1.0/business/azure-keys/3");

	[Fact]
	public Task NotFound_RaisesApiException()
		=> KeyNotFoundShouldFailAsync((c, ct) => c.AzureKeys.GetIdentityAsync(ct));
}
