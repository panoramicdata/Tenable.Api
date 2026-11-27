using System.Net;
using System.Text.Json;
using Tenable.Api.Platform.Models.SensorProfiles;

namespace Tenable.Api.Test.Platform;

public class PlatformSensorProfilesTests
{
	private const string ProfileId = "52cddf58-f10f-49f6-969f-d17f623171f5";

	private const string AgentProfileJson = """
		{"name": "US-1A Sensors", "description": "Sensors for US-1A.", "profile_uuid": "52cddf58-f10f-49f6-969f-d17f623171f5",
		 "created": "2026-07-19T00:11:47.227483Z", "updated": "2026-07-19T00:12:00Z",
		 "config": {"version": "11.0.0", "pluginset": "latest", "immediate_plugin_update": true, "plugin_update_interval_hours": 4,
		   "update_disabled": false, "container_public_key": "fake-public-key",
		   "modules": {"com.tenable.nessus_agent": {"enabled": true, "settings": [{"setting": "backend_log_level", "value": "normal"}]},
		               "com.tenable.agent_identifier_service": {"enabled": true, "open_agent_port": 5050},
		               "com.tenable.fredi_module": {"enabled": false, "base_inventory_freq": 2}},
		   "resources": {"cpu_quota": 30}}}
		""";

	[Fact]
	public async Task List_ReadsProfiles()
	{
		var response = $$"""{"profiles": [{{AgentProfileJson}}]}""";
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.SensorProfiles.ListAsync(SensorProfileType.Agent, ct), response);
		call.ShouldBe(HttpMethod.Get, "/sensors/profiles/agent");

		var list = await ReadWhenReadOnlyAsync<TenableCloudClient, SensorProfileList>((c, ct) => c.Platform.SensorProfiles.ListAsync(SensorProfileType.Agent, ct), response);
		var profile = list.Profiles.Should().ContainSingle().Subject;
		profile.Should().BeEquivalentTo(
			new SensorProfile
			{
				Name = "US-1A Sensors",
				Description = "Sensors for US-1A.",
				ProfileUuid = ProfileId,
				Created = new DateTimeOffset(2026, 7, 19, 0, 11, 47, 227, TimeSpan.Zero).AddTicks(4830),
				Updated = new DateTimeOffset(2026, 7, 19, 0, 12, 0, TimeSpan.Zero),
				Config = new SensorProfileConfig
				{
					Version = "11.0.0",
					Pluginset = "latest",
					ImmediatePluginUpdate = true,
					PluginUpdateIntervalHours = 4,
					UpdateDisabled = false,
					ContainerPublicKey = "fake-public-key",
					Resources = new SensorProfileResources { CpuQuota = 30 }
				}
			},
			o => o.Excluding(p => p.Config!.Modules));
		var modules = profile.Config!.Modules!;
		modules["com.tenable.nessus_agent"].Settings!.Should().ContainSingle().Which.Value!.Value.GetString().Should().Be("normal");
		modules["com.tenable.nessus_agent"].Settings![0].Setting.Should().Be("backend_log_level");
		modules["com.tenable.agent_identifier_service"].Should().BeEquivalentTo(new SensorProfileModule { Enabled = true, OpenAgentPort = 5050 });
		modules["com.tenable.fredi_module"].Should().BeEquivalentTo(new SensorProfileModule { Enabled = false, BaseInventoryFreq = 2 });
	}

	[Fact]
	public async Task Create_PostsProfile()
	{
		var request = new SensorProfileRequest
		{
			Name = "Office Scanners",
			Description = "d",
			Config = new SensorProfileConfig
			{
				Version = "10.10.1",
				Pluginset = "latest",
				UpdateDisabled = false,
				Modules = new Dictionary<string, SensorProfileModule>
				{
					["com.tenable.nessus_agent"] = new() { Enabled = true, Settings = [new SensorProfileSetting { Setting = "backend_log_level", Value = JsonSerializer.SerializeToElement("debug") }] }
				}
			}
		};
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.SensorProfiles.CreateAsync(SensorProfileType.Scanners, request, ct), """{"uuid": "ed52a53d-658f-4a22-8ea7-e21d0d530e9c"}""");
		call.ShouldBe(HttpMethod.Post, "/sensors/profiles/scanners", body: """{"name":"Office Scanners","description":"d","config":{"version":"10.10.1","pluginset":"latest","update_disabled":false,"modules":{"com.tenable.nessus_agent":{"enabled":true,"settings":[{"setting":"backend_log_level","value":"debug"}]}}}}""");

		var created = await TestClient.ReadAsync<TenableCloudClient, SensorProfileId>((c, ct) => c.Platform.SensorProfiles.CreateAsync(SensorProfileType.Scanners, request, ct), """{"uuid": "ed52a53d-658f-4a22-8ea7-e21d0d530e9c"}""");
		created.Uuid.Should().Be("ed52a53d-658f-4a22-8ea7-e21d0d530e9c");
	}

	[Fact]
	public async Task Get_ReadsProfile()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.SensorProfiles.GetAsync(SensorProfileType.Agent, Guid.Parse(ProfileId), ct), AgentProfileJson);
		call.ShouldBe(HttpMethod.Get, "/sensors/profiles/agent/" + ProfileId);

		var profile = await TestClient.ReadAsync<TenableCloudClient, SensorProfile>((c, ct) => c.Platform.SensorProfiles.GetAsync(SensorProfileType.Agent, Guid.Parse(ProfileId), ct), AgentProfileJson);
		profile.ProfileUuid.Should().Be(ProfileId);
	}

	[Fact]
	public async Task Update_PutsProfile()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.SensorProfiles.UpdateAsync(SensorProfileType.Scanners, Guid.Parse(ProfileId), new SensorProfileRequest { Name = "n" }, ct), "{}");
		call.ShouldBe(HttpMethod.Put, "/sensors/profiles/scanners/" + ProfileId, body: """{"name":"n"}""");
	}

	[Fact]
	public async Task Delete_ReadsTask()
	{
		const string Response = """{"task_id": "7abae2f3-544d-497f-b0f0-447d03b7cd55", "container_uuid": "3cb182bb-b8ba-4025-9e59-9a81b8a64b5a", "status": "NEW", "message": "Deleting profile", "request_status_id": "908ab186-e188-47b4-96f4-131cd52adfee"}""";
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.SensorProfiles.DeleteAsync(SensorProfileType.Agent, Guid.Parse(ProfileId), ct), Response);
		call.ShouldBe(HttpMethod.Delete, "/sensors/profiles/agent/" + ProfileId);

		var result = await TestClient.ReadAsync<TenableCloudClient, SensorProfileDeleteResult>((c, ct) => c.Platform.SensorProfiles.DeleteAsync(SensorProfileType.Agent, Guid.Parse(ProfileId), ct), Response);
		result.Should().BeEquivalentTo(new SensorProfileDeleteResult
		{
			TaskId = "7abae2f3-544d-497f-b0f0-447d03b7cd55",
			ContainerUuid = "3cb182bb-b8ba-4025-9e59-9a81b8a64b5a",
			Status = "NEW",
			Message = "Deleting profile",
			RequestStatusId = "908ab186-e188-47b4-96f4-131cd52adfee"
		});
	}

	[Fact]
	public async Task Clone_PostsNameAndDescription()
	{
		var request = new SensorProfileCloneRequest { Name = "Copy", Description = "c" };
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.SensorProfiles.CloneAsync(SensorProfileType.Agent, Guid.Parse(ProfileId), request, ct), """{"uuid": "u"}""");
		call.ShouldBe(HttpMethod.Post, "/sensors/profiles/agent/" + ProfileId + "/clone", body: """{"name":"Copy","description":"c"}""");
	}

	[Fact]
	public async Task ListFeedVersions_ReadsPluginSets()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.SensorProfiles.ListFeedVersionsAsync(ct), """["202512101056"]""");
		call.ShouldBe(HttpMethod.Get, "/sensors/profiles/feed_versions");

		var versions = await TestClient.ReadAsync<TenableCloudClient, IReadOnlyList<string>>((c, ct) => c.Platform.SensorProfiles.ListFeedVersionsAsync(ct), """["202512101056", "202512100821"]""");
		versions.Should().Equal("202512101056", "202512100821");
	}

	[Fact]
	public async Task Writes_AreRefusedWhenReadOnly()
	{
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.Platform.SensorProfiles.UpdateAsync(SensorProfileType.Agent, Guid.Parse(ProfileId), new SensorProfileRequest { Name = "n" }, ct), "PUT", "sensors/profiles/agent/" + ProfileId);
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.Platform.SensorProfiles.CreateAsync(SensorProfileType.Agent, new SensorProfileRequest { Name = "n" }, ct), "POST", "sensors/profiles/agent");
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.Platform.SensorProfiles.CloneAsync(SensorProfileType.Agent, Guid.Parse(ProfileId), new SensorProfileCloneRequest { Name = "n" }, ct), "POST", "sensors/profiles/agent/" + ProfileId + "/clone");
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.Platform.SensorProfiles.DeleteAsync(SensorProfileType.Scanners, Guid.Parse(ProfileId), ct), "DELETE", "sensors/profiles/scanners/" + ProfileId);
	}

	[Fact]
	public Task Forbidden_RaisesApiException()
		=> TestClient.ShouldFailAsync<TenableCloudClient>(
			(c, ct) => c.Platform.SensorProfiles.ListFeedVersionsAsync(ct),
			HttpStatusCode.Forbidden,
			"""{"message": "Forbidden"}""",
			"Forbidden");
}
