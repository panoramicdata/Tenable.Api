using System.Net;
using Tenable.Api.Platform.Models.Scanners;

namespace Tenable.Api.Test.Platform;

public class PlatformScannerConfigTests
{
	private const string ConfigJson = """{"concurrent_update": {"enabled": true, "max_concurrent_update": 5}}""";

	[Fact]
	public async Task Get_ReadsConfiguration()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.ScannerConfig.GetAsync(ct), ConfigJson);
		call.ShouldBe(HttpMethod.Get, "/scanners/config");

		var config = await ReadWhenReadOnlyAsync<TenableCloudClient, ScannerConfiguration>((c, ct) => c.Platform.ScannerConfig.GetAsync(ct), ConfigJson);
		config.ConcurrentUpdate.Should().BeEquivalentTo(new ConcurrentUpdateSettings { Enabled = true, MaxConcurrentUpdate = 5 });
	}

	[Fact]
	public async Task Update_PutsConfiguration()
	{
		var request = new ScannerConfiguration { ConcurrentUpdate = new ConcurrentUpdateSettings { Enabled = false, MaxConcurrentUpdate = 2 } };
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.ScannerConfig.UpdateAsync(request, ct), ConfigJson);
		call.ShouldBe(HttpMethod.Put, "/scanners/config", body: """{"concurrent_update":{"enabled":false,"max_concurrent_update":2}}""");

		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.Platform.ScannerConfig.UpdateAsync(request, ct), "PUT", "scanners/config");
	}

	[Fact]
	public Task Forbidden_RaisesApiException()
		=> TestClient.ShouldFailAsync<TenableCloudClient>(
			(c, ct) => c.Platform.ScannerConfig.GetAsync(ct),
			HttpStatusCode.Forbidden,
			"""{"statusCode": 403, "error": "Forbidden", "message": "You do not have permission"}""",
			"You do not have permission");
}
