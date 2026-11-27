using Tenable.Api.Asm.Models;
using static Tenable.Api.Test.Support.AsmKeysTestKit;
using static Tenable.Api.Test.Support.RecordedCallAssertions;

namespace Tenable.Api.Test.Asm;

public class AsmCloudflareKeysTests
{
	[Fact]
	public Task List_ReadsKeys()
		=> KeyListShouldReadKeysAsync((c, ct) => c.CloudflareKeys.ListAsync(ct), "/api/1.0/business/cloudflare-keys");

	[Fact]
	public Task Create_PostsApiKey()
		=> KeyCreateShouldPostAsync(
			(c, ct) => c.CloudflareKeys.CreateAsync(new CloudflareKeyCreateRequest { Name = "Edge", ApiKey = "fake-key" }, ct),
			"/api/1.0/business/cloudflare-keys",
			"""{"api_key":"fake-key","name":"Edge"}""");

	[Fact]
	public Task Update_PostsName()
		=> KeyUpdateShouldPostNameAsync((c, request, ct) => c.CloudflareKeys.UpdateAsync(3, request, ct), "/api/1.0/business/cloudflare-keys/3");

	[Fact]
	public Task Delete_SendsDelete()
		=> KeyDeleteShouldSendDeleteAsync((c, ct) => c.CloudflareKeys.DeleteAsync(3, ct), "/api/1.0/business/cloudflare-keys/3");

	[Fact]
	public async Task ListZones_ReadsZones()
	{
		const string Response = """{"zones": [{"zone": "example.com", "source_id": 21}]}""";
		var call = await TestClient.CaptureAsync<TenableAsmClient>((c, ct) => c.CloudflareKeys.ListZonesAsync(3, ct), Response);
		call.ShouldBe(HttpMethod.Get, "/api/1.0/business/cloudflare-keys/3/zones");

		var zones = await ReadWhenReadOnlyAsync<TenableAsmClient, CloudflareZoneList>((c, ct) => c.CloudflareKeys.ListZonesAsync(3, ct), Response);
		zones.Zones.Should().ContainSingle().Which.Should().BeEquivalentTo(new CloudflareZone { Zone = "example.com", SourceId = 21 });
	}

	[Fact]
	public Task NotFound_RaisesApiException()
		=> KeyNotFoundShouldFailAsync((c, ct) => c.CloudflareKeys.ListZonesAsync(99, ct));
}
