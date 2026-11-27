using System.Net;
using Tenable.Api.Platform.Models.Agents;

namespace Tenable.Api.Test.Platform;

public class PlatformAgentConfigTests
{
	private const string Path = "/scanners/null/agents/config";

	private const string ConfigJson = """
		{"auto_unlink": {"enabled": false, "expiration": 30}, "concurrent_update": {"enabled": true, "max_concurrent_update": 500},
		"software_update": true, "hybrid_scanning_enabled": false}
		""";

	[Fact]
	public async Task Get_GetsAndReadsConfig()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.AgentConfig.GetAsync(ct), ConfigJson);
		call.ShouldBe(HttpMethod.Get, Path);

		var config = await ReadWhenReadOnlyAsync<TenableCloudClient, AgentConfig>((c, ct) => c.Platform.AgentConfig.GetAsync(ct), ConfigJson);
		config.Should().BeEquivalentTo(new AgentConfig
		{
			AutoUnlink = new AgentAutoUnlink { Enabled = false, Expiration = 30 },
			ConcurrentUpdate = new AgentConcurrentUpdate { Enabled = true, MaxConcurrentUpdate = 500 },
			SoftwareUpdate = true,
			HybridScanningEnabled = false
		});
	}

	[Fact]
	public async Task Update_PutsOnlyTheSettingsGiven()
	{
		var request = new AgentConfig { ConcurrentUpdate = new AgentConcurrentUpdate { MaxConcurrentUpdate = 100 }, SoftwareUpdate = false };
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.AgentConfig.UpdateAsync(request, ct), ConfigJson);
		call.ShouldBe(HttpMethod.Put, Path, body: """{"concurrent_update":{"max_concurrent_update":100},"software_update":false}""");

		var config = await TestClient.ReadAsync<TenableCloudClient, AgentConfig>((c, ct) => c.Platform.AgentConfig.UpdateAsync(request, ct), ConfigJson);
		config.ConcurrentUpdate!.MaxConcurrentUpdate.Should().Be(500);

		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.Platform.AgentConfig.UpdateAsync(request, ct), "PUT", Path);
	}

	[Fact]
	public Task Forbidden_RaisesApiException()
		=> TestClient.ShouldFailAsync<TenableCloudClient>(
			(c, ct) => c.Platform.AgentConfig.UpdateAsync(new AgentConfig { SoftwareUpdate = true }, ct),
			HttpStatusCode.Forbidden,
			"""{"error": "Forbidden"}""",
			"Forbidden");
}
