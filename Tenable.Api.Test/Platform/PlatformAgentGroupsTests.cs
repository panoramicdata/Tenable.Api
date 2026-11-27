using System.Net;
using Tenable.Api.Platform.Models.Agents;
using static Tenable.Api.Test.Support.PlatformAgentsTestKit;

namespace Tenable.Api.Test.Platform;

public class PlatformAgentGroupsTests
{
	private const string Base = "/scanners/null/agent-groups";

	private const string GroupJson = """
		{"id": 106592, "uuid": "9bd87b50-7349-4a52-8a41-573b9a4b9bb6", "name": "Western Region", "creation_date": 1765379900, "last_modification_date": 1765379901,
		"timestamp": 1765379902, "shared": 1, "owner": "system", "owner_id": 1, "owner_name": "System", "owner_uuid": "1bd703af-b2aa-4a82-ad8d-b883381a873f",
		"user_permissions": 128, "agents_count": 0}
		""";

	[Fact]
	public async Task List_GetsAndReadsGroups()
	{
		var json = $$"""{"groups": [{{GroupJson}}]}""";
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.AgentGroups.ListAsync(ct), json);
		call.ShouldBe(HttpMethod.Get, Base);

		var list = await ReadWhenReadOnlyAsync<TenableCloudClient, AgentGroupList>((c, ct) => c.Platform.AgentGroups.ListAsync(ct), json);
		list.Groups.Should().ContainSingle().Which.Should().BeEquivalentTo(ExpectedGroup());
	}

	[Fact]
	public async Task Create_PostsName()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.AgentGroups.CreateAsync(new AgentGroupRequest { Name = "Western Region" }, ct), GroupJson);
		call.ShouldBe(HttpMethod.Post, Base, body: """{"name":"Western Region"}""");

		var group = await TestClient.ReadAsync<TenableCloudClient, AgentGroup>((c, ct) => c.Platform.AgentGroups.CreateAsync(new AgentGroupRequest { Name = "x" }, ct), GroupJson);
		group.Should().BeEquivalentTo(ExpectedGroup());
	}

	[Fact]
	public async Task Get_SendsOptionsAndReadsAgents()
	{
		var json = GroupJson.Replace("\"agents_count\": 0}", $"\"agents_count\": 1, \"agents\": [{AgentJson}]}}", StringComparison.Ordinal);
		var options = new AgentListOptions { Filters = ["core_version:lt:10.0.0"], Limit = 10 };
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.AgentGroups.GetAsync("9bd87b50-7349-4a52-8a41-573b9a4b9bb6", options, ct), json);
		call.ShouldBe(HttpMethod.Get, $"{Base}/9bd87b50-7349-4a52-8a41-573b9a4b9bb6", "?f=core_version%3Alt%3A10.0.0&limit=10");

		var group = await TestClient.ReadAsync<TenableCloudClient, AgentGroup>((c, ct) => c.Platform.AgentGroups.GetAsync("106592", null, ct), json);
		group.AgentsCount.Should().Be(1);
		group.Agents.Should().ContainSingle().Which.Should().BeEquivalentTo(ExpectedAgent());
	}

	[Fact]
	public async Task Rename_PutsNameAndReadsGroupsEnvelope()
	{
		const string json = """
			{"groups": [{"owner_uuid": "2e3a71fc-2442-4024-9fee-085cc61750cb", "created": 1784303540400, "modified": 1784303617809,
			"container_uuid": "d6c3e937-4467-4171-92d8-debf5ef3c917", "uuid": "e069b272-ed76-487a-8cf9-1c32836698b7", "id": 183709, "name": "NewName",
			"agents_count": 0, "default_permissions": 16, "shared": 1, "user_permissions": 128, "created_in_seconds": 1784303540, "modified_in_seconds": 1784303617}]}
			""";
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.AgentGroups.RenameAsync(183709, new AgentGroupRequest { Name = "NewName" }, ct), json);
		call.ShouldBe(HttpMethod.Put, $"{Base}/183709", body: """{"name":"NewName"}""");

		var list = await TestClient.ReadAsync<TenableCloudClient, AgentGroupList>((c, ct) => c.Platform.AgentGroups.RenameAsync(183709, new AgentGroupRequest { Name = "NewName" }, ct), json);
		list.Groups.Should().ContainSingle().Which.Should().BeEquivalentTo(new AgentGroup
		{
			OwnerUuid = "2e3a71fc-2442-4024-9fee-085cc61750cb",
			Created = 1784303540400,
			Modified = 1784303617809,
			ContainerUuid = "d6c3e937-4467-4171-92d8-debf5ef3c917",
			Uuid = "e069b272-ed76-487a-8cf9-1c32836698b7",
			Id = 183709,
			Name = "NewName",
			AgentsCount = 0,
			DefaultPermissions = 16,
			Shared = true,
			UserPermissions = 128,
			CreatedInSeconds = DateTimeOffset.FromUnixTimeSeconds(1784303540),
			ModifiedInSeconds = DateTimeOffset.FromUnixTimeSeconds(1784303617)
		});
	}

	[Fact]
	public async Task Delete_DeletesGroup()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.AgentGroups.DeleteAsync(106592, ct), "{}");
		call.ShouldBe(HttpMethod.Delete, $"{Base}/106592");
	}

	[Fact]
	public async Task AddAgent_PutsMembership()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.AgentGroups.AddAgentAsync(106592, 643, ct), "{}");
		call.ShouldBe(HttpMethod.Put, $"{Base}/106592/agents/643");
	}

	[Fact]
	public async Task RemoveAgent_DeletesMembership()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.AgentGroups.RemoveAgentAsync(106592, 643, ct), "{}");
		call.ShouldBe(HttpMethod.Delete, $"{Base}/106592/agents/643");
	}

	[Fact]
	public async Task Writes_AreRefusedWhenReadOnly()
	{
		var request = new AgentGroupRequest { Name = "x" };
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.Platform.AgentGroups.CreateAsync(request, ct), "POST", Base);
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.Platform.AgentGroups.RenameAsync(1, request, ct), "PUT", $"{Base}/1");
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.Platform.AgentGroups.DeleteAsync(1, ct), "DELETE", $"{Base}/1");
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.Platform.AgentGroups.AddAgentAsync(1, 2, ct), "PUT", $"{Base}/1/agents/2");
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.Platform.AgentGroups.RemoveAgentAsync(1, 2, ct), "DELETE", $"{Base}/1/agents/2");
	}

	[Fact]
	public Task NotFound_RaisesApiException()
		=> TestClient.ShouldFailAsync<TenableCloudClient>(
			(c, ct) => c.Platform.AgentGroups.GetAsync("99", null, ct),
			HttpStatusCode.NotFound,
			"""{"error": "Agent group not found"}""",
			"Agent group not found");

	private static AgentGroup ExpectedGroup() => new()
	{
		Id = 106592,
		Uuid = "9bd87b50-7349-4a52-8a41-573b9a4b9bb6",
		Name = "Western Region",
		CreationDate = DateTimeOffset.FromUnixTimeSeconds(1765379900),
		LastModificationDate = DateTimeOffset.FromUnixTimeSeconds(1765379901),
		Timestamp = DateTimeOffset.FromUnixTimeSeconds(1765379902),
		Shared = true,
		Owner = "system",
		OwnerId = 1,
		OwnerName = "System",
		OwnerUuid = "1bd703af-b2aa-4a82-ad8d-b883381a873f",
		UserPermissions = 128,
		AgentsCount = 0
	};
}
