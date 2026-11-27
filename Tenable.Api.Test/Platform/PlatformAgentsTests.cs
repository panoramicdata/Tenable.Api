using System.Net;
using System.Text.Json;
using Tenable.Api.Platform.Models.Agents;
using Tenable.Api.Platform.Models.Paging;
using static Tenable.Api.Test.Support.PlatformAgentsTestKit;

namespace Tenable.Api.Test.Platform;

public class PlatformAgentsTests
{
	private static readonly string PageJson = $$$"""{"agents": [{{{AgentJson}}}], "pagination": {"total": 3, "limit": 50, "offset": 0, "sort": [{"name": "name", "order": "asc"}]}}""";

	[Fact]
	public async Task GetSafeModeSummary_GetsAndReadsCounts()
	{
		const string json = """
			{"container_uuid": "270f4c4c-4c4c-4c4c-4c4c-be827c004c4c", "user_uuid": "4a5e4c4c-4c4c-4c4c-4c4c-0f1f1994c4c4", "site": "na-accounts",
			"agent_safe_mode_count": {"total": 16, "by_version": {"10.8.3": 16}, "by_platform": {"DARWIN": 8, "WINDOWS": 8}}, "time_stamp": 1773330158635}
			""";
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.Agents.GetSafeModeSummaryAsync(ct), json);
		call.ShouldBe(HttpMethod.Get, "/agents/safe-mode-summary");

		var summary = await TestClient.ReadAsync<TenableCloudClient, AgentSafeModeSummary>((c, ct) => c.Platform.Agents.GetSafeModeSummaryAsync(ct), json);
		summary.Should().BeEquivalentTo(new AgentSafeModeSummary
		{
			ContainerUuid = "270f4c4c-4c4c-4c4c-4c4c-be827c004c4c",
			UserUuid = "4a5e4c4c-4c4c-4c4c-4c4c-0f1f1994c4c4",
			Site = "na-accounts",
			AgentSafeModeCount = new AgentSafeModeCount
			{
				Total = 16,
				ByVersion = new Dictionary<string, int> { ["10.8.3"] = 16 },
				ByPlatform = new Dictionary<string, int> { ["DARWIN"] = 8, ["WINDOWS"] = 8 }
			},
			TimeStamp = 1773330158635
		});
	}

	[Fact]
	public async Task ListByGroup_SendsOptionsAndReadsAgents()
	{
		var options = new AgentListOptions
		{
			Filters = ["name:match:laptop", "platform:eq:WINDOWS"],
			FilterType = "or",
			Wildcard = "wild",
			WildcardFields = "name,ip",
			Limit = 100,
			Offset = 200,
			Sort = "name:desc"
		};
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.Agents.ListByGroupAsync(8, options, ct), PageJson);
		call.ShouldBe(HttpMethod.Get, "/scanners/null/agent-groups/8/agents",
			"?w=wild&wf=name%2Cip&f=name%3Amatch%3Alaptop&f=platform%3Aeq%3AWINDOWS&ft=or&limit=100&offset=200&sort=name%3Adesc");

		var page = await TestClient.ReadAsync<TenableCloudClient, AgentPage>((c, ct) => c.Platform.Agents.ListByGroupAsync(8, null, ct), PageJson);
		page.Agents.Should().ContainSingle().Which.Should().BeEquivalentTo(ExpectedAgent());
		page.Pagination.Should().BeEquivalentTo(new ListPagination { Total = 3, Limit = 50, Offset = 0, Sort = [new ListSort { Name = "name", Order = "asc" }] });
	}

	[Fact]
	public async Task List_GetsAgents()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.Agents.ListAsync(null, ct), PageJson);
		call.ShouldBe(HttpMethod.Get, "/scanners/null/agents");

		var page = await ReadWhenReadOnlyAsync<TenableCloudClient, AgentPage>((c, ct) => c.Platform.Agents.ListAsync(new AgentListOptions { Limit = 5 }, ct), PageJson);
		page.Agents.Should().ContainSingle().Which.Id.Should().Be(643);
	}

	[Fact]
	public async Task Get_GetsAndReadsAgent()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.Agents.GetAsync(643, ct), AgentJson);
		call.ShouldBe(HttpMethod.Get, "/scanners/null/agents/643");

		var agent = await TestClient.ReadAsync<TenableCloudClient, Agent>((c, ct) => c.Platform.Agents.GetAsync(643, ct), AgentJson);
		agent.Should().BeEquivalentTo(ExpectedAgent());
	}

	[Fact]
	public async Task Rename_PatchesName()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.Agents.RenameAsync("d59d1f5b-f775-4061-9e36-fae22ab7518f", new AgentRenameRequest { Name = "DESKTOP-2" }, ct), AgentJson);
		call.ShouldBe(HttpMethod.Patch, "/scanners/null/agents/d59d1f5b-f775-4061-9e36-fae22ab7518f", body: """{"name":"DESKTOP-2"}""");

		var agent = await TestClient.ReadAsync<TenableCloudClient, Agent>((c, ct) => c.Platform.Agents.RenameAsync("643", new AgentRenameRequest { Name = "DESKTOP-2" }, ct), AgentJson);
		agent.Name.Should().Be("DESKTOP-1");
	}

	[Fact]
	public async Task Unlink_DeletesAgent()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.Agents.UnlinkAsync(643, ct), "{}");
		call.ShouldBe(HttpMethod.Delete, "/scanners/null/agents/643");
	}

	[Fact]
	public async Task SendDirective_PostsRestartAndReadsInstruction()
	{
		const string json = """
			{"container_uuid": "1a2b3c4d-1111-2222-3333-444455556666", "uuid": "9f8e7d6c-aaaa-bbbb-cccc-ddddeeeeffff", "sensor_uuid": "0b1c2d3e-5555-6666-7777-888899990000",
			"owner_uuid": "7e6d5c4b-9999-8888-7777-666655554444", "type": "restart", "status": "pending", "created": 1790825543771, "modified": 1790825543772,
			"results_blob_size": 0, "options": {"hard": false, "idle": true}, "ttl": 604800, "id": "9f8e7d6c-aaaa-bbbb-cccc-ddddeeeeffff"}
			""";
		var directive = new AgentDirective { Type = AgentDirectiveType.Restart, Options = new AgentDirectiveOptions { Hard = false, Idle = true } };
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.Agents.SendDirectiveAsync(643, directive, ct), json);
		call.ShouldBe(HttpMethod.Post, "/scanners/null/agents/643/directives", body: """{"type":"restart","options":{"hard":false,"idle":true}}""");

		var result = await TestClient.ReadAsync<TenableCloudClient, AgentDirectiveResult>((c, ct) => c.Platform.Agents.SendDirectiveAsync(643, directive, ct), json);
		result.Should().BeEquivalentTo(new AgentDirectiveResult
		{
			ContainerUuid = "1a2b3c4d-1111-2222-3333-444455556666",
			Uuid = "9f8e7d6c-aaaa-bbbb-cccc-ddddeeeeffff",
			SensorUuid = "0b1c2d3e-5555-6666-7777-888899990000",
			OwnerUuid = "7e6d5c4b-9999-8888-7777-666655554444",
			Type = "restart",
			Status = "pending",
			Created = 1790825543771,
			Modified = 1790825543772,
			ResultsBlobSize = 0,
			Ttl = 604800,
			Id = "9f8e7d6c-aaaa-bbbb-cccc-ddddeeeeffff"
		}, o => o.Excluding(r => r.Options));
		result.Options!.Value.GetProperty("idle").GetBoolean().Should().BeTrue();
		result.Options.Value.ValueKind.Should().Be(JsonValueKind.Object);
	}

	[Fact]
	public async Task SendDirective_PostsSettingsChange()
	{
		var directive = new AgentDirective
		{
			Type = AgentDirectiveType.Settings,
			Options = new AgentDirectiveOptions { Settings = [new AgentSettingChange { Setting = "backend_log_level", Value = "debug" }] }
		};
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.Agents.SendDirectiveAsync(643, directive, ct), "{}");
		call.Body.Should().Be("""{"type":"settings","options":{"settings":[{"setting":"backend_log_level","value":"debug"}]}}""");
	}

	[Fact]
	public async Task Writes_AreRefusedWhenReadOnly()
	{
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>(
			(c, ct) => c.Platform.Agents.RenameAsync("1", new AgentRenameRequest { Name = "x" }, ct), "PATCH", "scanners/null/agents/1");
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.Platform.Agents.UnlinkAsync(1, ct), "DELETE", "scanners/null/agents/1");
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>(
			(c, ct) => c.Platform.Agents.SendDirectiveAsync(1, new AgentDirective { Type = AgentDirectiveType.Restart }, ct), "POST", "scanners/null/agents/1/directives");
	}

	[Fact]
	public Task Conflict_RaisesApiException()
		=> TestClient.ShouldFailAsync<TenableCloudClient>(
			(c, ct) => c.Platform.Agents.SendDirectiveAsync(643, new AgentDirective { Type = AgentDirectiveType.Restart }, ct),
			HttpStatusCode.Conflict,
			"""{"error": "A restart is already in progress"}""",
			"A restart is already in progress");
}
