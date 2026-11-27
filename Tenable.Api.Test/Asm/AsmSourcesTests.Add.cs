using Tenable.Api.Asm.Models;
using static Tenable.Api.Test.Support.RecordedCallAssertions;

namespace Tenable.Api.Test.Asm;

public partial class AsmSourcesTests
{
	private const string BatchJson = """
		[{"id": 13, "keyword": "example.com", "warning": "w", "alreadyAdded": "a", "invalid": "i", "blacklisted": "b"}]
		""";

	[Fact]
	public async Task Add_PostsKeywordWithOptions()
	{
		var options = new SourceAddOptions { AsSubdomain = true, DontDiscover = false, IsElastic = true };
		await AddShouldPostAsync(
			(c, ct) => c.Sources.AddAsync(options, new SourceAddRequest { Keyword = "example.com" }, ct),
			"/api/1.0/source/add",
			"""{"keyword":"example.com"}""",
			"?as_subdomain=true&dont_discover=false&is_elastic=true");

		var bare = await TestClient.CaptureAsync<TenableAsmClient>((c, ct) => c.Sources.AddAsync(null, new SourceAddRequest { Keyword = "example.com" }, ct), AddedJson);
		bare.ShouldBe(HttpMethod.Post, "/api/1.0/source/add", body: """{"keyword":"example.com"}""");
	}

	[Fact]
	public Task AddIp_PostsIp()
		=> AddShouldPostAsync((c, ct) => c.Sources.AddIpAsync(new IpSourceAddRequest { Ip = "192.0.2.0/24" }, ct), "/api/1.0/source/ip/add", """{"ip":"192.0.2.0/24"}""");

	[Fact]
	public Task AddAsn_PostsAsn()
		=> AddShouldPostAsync((c, ct) => c.Sources.AddAsnAsync(new AsnSourceAddRequest { Asn = 64500 }, ct), "/api/1.0/source/asn/add", """{"asn":64500}""");

	[Fact]
	public Task AddTld_PostsTld()
		=> AddShouldPostAsync((c, ct) => c.Sources.AddTldAsync(new TldSourceAddRequest { Tld = "com" }, ct), "/api/1.0/source/tld/add", """{"tld":"com"}""");

	[Fact]
	public Task AddAws_PostsKeyAndName()
		=> AddShouldPostAsync((c, ct) => c.Sources.AddAwsAsync(new AwsSourceAddRequest { KeyId = 7, Name = "Prod account" }, ct), "/api/1.0/source/aws/add", """{"name":"Prod account","key_id":7}""");

	[Fact]
	public Task AddAzure_PostsKey()
		=> AddShouldPostAsync((c, ct) => c.Sources.AddAzureAsync(new SourceKeyRequest { KeyId = 7 }, ct), "/api/1.0/source/azure/add", """{"key_id":7}""");

	[Fact]
	public Task AddCloudflare_PostsKeyAndZone()
		=> AddShouldPostAsync((c, ct) => c.Sources.AddCloudflareAsync(new CloudflareSourceAddRequest { KeyId = 7, Zone = "example.com" }, ct), "/api/1.0/source/cloudflare/add", """{"zone":"example.com","key_id":7}""");

	[Fact]
	public async Task AddCloudflareZones_PostsKey()
	{
		var call = await TestClient.CaptureAsync<TenableAsmClient>((c, ct) => c.Sources.AddCloudflareZonesAsync(new SourceKeyRequest { KeyId = 7 }, ct), $"[{AddedJson}]");
		call.ShouldBe(HttpMethod.Post, "/api/1.0/sources/cloudflare/add", body: """{"key_id":7}""");

		var added = await TestClient.ReadAsync<TenableAsmClient, IReadOnlyList<Source>>((c, ct) => c.Sources.AddCloudflareZonesAsync(new SourceKeyRequest { KeyId = 7 }, ct), $"[{AddedJson}]");
		added.Should().ContainSingle().Which.Id.Should().Be(21);
		await ShouldBeRefusedWhenReadOnlyAsync<TenableAsmClient>((c, ct) => c.Sources.AddCloudflareZonesAsync(new SourceKeyRequest { KeyId = 7 }, ct), "POST", "sources/cloudflare/add");
	}

	[Fact]
	public async Task AddMany_PostsKeywords()
	{
		var options = new SourceBatchAddOptions { AsSubdomains = true, DontDiscover = true, IsElastic = false };
		var call = await TestClient.CaptureAsync<TenableAsmClient>((c, ct) => c.Sources.AddManyAsync(options, ["example.com", "example.org"], ct), BatchJson);
		call.ShouldBe(HttpMethod.Post, "/api/1.0/sources/add", "?as_subdomains=true&dont_discover=true&is_elastic=false", body: """["example.com","example.org"]""");

		var results = await TestClient.ReadAsync<TenableAsmClient, IReadOnlyList<SourceBatchResult>>((c, ct) => c.Sources.AddManyAsync(null, ["example.com"], ct), BatchJson);
		results.Should().BeEquivalentTo([new SourceBatchResult { Id = 13, Keyword = "example.com", Warning = "w", AlreadyAdded = "a", Invalid = "i", Blocked = "b" }]);
	}

	[Fact]
	public async Task AddIps_PostsRanges()
	{
		var call = await TestClient.CaptureAsync<TenableAsmClient>((c, ct) => c.Sources.AddIpsAsync(["192.0.2.0-192.0.2.255"], ct), BatchJson);
		call.ShouldBe(HttpMethod.Post, "/api/1.0/sources/ip/add", body: """["192.0.2.0-192.0.2.255"]""");
		await ShouldBeRefusedWhenReadOnlyAsync<TenableAsmClient>((c, ct) => c.Sources.AddIpsAsync(["192.0.2.1"], ct), "POST", "sources/ip/add");
	}
}
