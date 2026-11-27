using System.Net;
using Tenable.Api.Platform.Models.Agents;
using static Tenable.Api.Test.Support.PlatformAgentsTestKit;

namespace Tenable.Api.Test.Platform;

public class PlatformAgentTasksTests
{
	private const string Agents = "/scanners/null/agents/_bulk";

	private const string Group = "/scanners/null/agent-groups/8/agents/_bulk";

	private const string TaskUuid = "7aaae2f3-544d-497f-b0f0-447d03d7cd55";

	private const string SelectionBody = """{"criteria":{"all_agents":true},"not_items":[1,2,"d59d1f5b-f775-4061-9e36-fae22ab7518f"]}""";

	private const string DirectiveBody = """{"directive":{"type":"restart","options":{"hard":true,"idle":true}},"criteria":{"all_agents":true},"not_items":[1234]}""";

	[Fact]
	public async Task GetGroupTask_GetsAndReadsStatus()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.AgentTasks.GetGroupTaskAsync(8, TaskUuid, ct), BulkTaskJson);
		call.ShouldBe(HttpMethod.Get, $"{Group}/{TaskUuid}");

		var task = await ReadWhenReadOnlyAsync<TenableCloudClient, AgentBulkTask>((c, ct) => c.Platform.AgentTasks.GetGroupTaskAsync(8, TaskUuid, ct), BulkTaskJson);
		task.Should().BeEquivalentTo(ExpectedBulkTask());
	}

	[Fact]
	public async Task AddToGroup_PostsSelection()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.AgentTasks.AddToGroupAsync("8", Selection(), ct), BulkTaskJson);
		call.ShouldBe(HttpMethod.Post, $"{Group}/add", body: SelectionBody);

		var task = await TestClient.ReadAsync<TenableCloudClient, AgentBulkTask>((c, ct) => c.Platform.AgentTasks.AddToGroupAsync("8", Selection(), ct), BulkTaskJson);
		task.Should().BeEquivalentTo(ExpectedBulkTask());
	}

	[Fact]
	public async Task SendGroupDirective_PostsSelectionAndDirective()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.AgentTasks.SendGroupDirectiveAsync(8, RestartRequest(), ct), BulkTaskJson);
		call.ShouldBe(HttpMethod.Post, $"{Group}/directive", body: DirectiveBody);
	}

	[Fact]
	public async Task RemoveFromGroup_PostsSelection()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.AgentTasks.RemoveFromGroupAsync(8, Selection(), ct), BulkTaskJson);
		call.ShouldBe(HttpMethod.Post, $"{Group}/remove", body: SelectionBody);
	}

	[Fact]
	public async Task GetTask_GetsStatus()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.AgentTasks.GetTaskAsync(TaskUuid, ct), BulkTaskJson);
		call.ShouldBe(HttpMethod.Get, $"{Agents}/{TaskUuid}");
	}

	[Fact]
	public async Task AddToNetwork_PostsNetworkAndFilters()
	{
		var request = new AgentNetworkBulkRequest
		{
			NetworkUuid = "5f2a8b5e-0000-4000-8000-000000000001",
			Criteria = new AgentBulkCriteria
			{
				Wildcard = "laptop",
				Filters = ["name:match:laptop", "core_version:lt:10.0.0"],
				FilterType = "or",
				HardcodedFilters = ["platform:eq:WINDOWS"]
			},
			Items = [17]
		};
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.AgentTasks.AddToNetworkAsync(request, ct), BulkTaskJson);
		call.ShouldBe(HttpMethod.Post, $"{Agents}/addToNetwork",
			body: """{"network_uuid":"5f2a8b5e-0000-4000-8000-000000000001","criteria":{"wildcard":"laptop","filters":["name:match:laptop","core_version:lt:10.0.0"],"filter_type":"or","hardcoded_filters":["platform:eq:WINDOWS"]},"items":[17]}""");
	}

	[Fact]
	public async Task AssignToProfile_PostsProfileOrNone()
	{
		var assign = new AgentProfileBulkRequest { ProfileUuid = "6a1b2c3d-0000-4000-8000-000000000002", Items = ["d59d1f5b-f775-4061-9e36-fae22ab7518f"] };
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.AgentTasks.AssignToProfileAsync(assign, ct), BulkTaskJson);
		call.ShouldBe(HttpMethod.Post, $"{Agents}/assignToProfile",
			body: """{"profile_uuid":"6a1b2c3d-0000-4000-8000-000000000002","items":["d59d1f5b-f775-4061-9e36-fae22ab7518f"]}""");

		var remove = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.AgentTasks.AssignToProfileAsync(new AgentProfileBulkRequest { Items = [5] }, ct), BulkTaskJson);
		remove.Body.Should().Be("""{"items":[5]}""", "no profile removes the agents from theirs");
	}

	[Fact]
	public async Task SendDirective_PostsSelectionAndDirective()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.AgentTasks.SendDirectiveAsync(RestartRequest(), ct), BulkTaskJson);
		call.ShouldBe(HttpMethod.Post, $"{Agents}/directive", body: DirectiveBody);
	}

	[Fact]
	public async Task RemoveFromNetwork_PostsNetwork()
	{
		var request = new AgentNetworkBulkRequest { NetworkUuid = "5f2a8b5e-0000-4000-8000-000000000001", Criteria = new AgentBulkCriteria { AllAgents = true } };
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.AgentTasks.RemoveFromNetworkAsync(request, ct), BulkTaskJson);
		call.ShouldBe(HttpMethod.Post, $"{Agents}/removeFromNetwork", body: """{"network_uuid":"5f2a8b5e-0000-4000-8000-000000000001","criteria":{"all_agents":true}}""");
	}

	[Fact]
	public async Task Unlink_PostsSelection()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.AgentTasks.UnlinkAsync(Selection(), ct), BulkTaskJson);
		call.ShouldBe(HttpMethod.Post, $"{Agents}/unlink", body: SelectionBody);
	}

	[Fact]
	public async Task GroupWrites_AreRefusedWhenReadOnly()
	{
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.Platform.AgentTasks.AddToGroupAsync("8", Selection(), ct), "POST", $"{Group}/add");
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.Platform.AgentTasks.SendGroupDirectiveAsync(8, RestartRequest(), ct), "POST", $"{Group}/directive");
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.Platform.AgentTasks.RemoveFromGroupAsync(8, Selection(), ct), "POST", $"{Group}/remove");
	}

	[Fact]
	public async Task AgentWrites_AreRefusedWhenReadOnly()
	{
		var network = new AgentNetworkBulkRequest { NetworkUuid = "n" };
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.Platform.AgentTasks.AddToNetworkAsync(network, ct), "POST", $"{Agents}/addToNetwork");
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>(
			(c, ct) => c.Platform.AgentTasks.AssignToProfileAsync(new AgentProfileBulkRequest(), ct), "POST", $"{Agents}/assignToProfile");
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.Platform.AgentTasks.SendDirectiveAsync(RestartRequest(), ct), "POST", $"{Agents}/directive");
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.Platform.AgentTasks.RemoveFromNetworkAsync(network, ct), "POST", $"{Agents}/removeFromNetwork");
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.Platform.AgentTasks.UnlinkAsync(Selection(), ct), "POST", $"{Agents}/unlink");
	}

	[Fact]
	public Task Forbidden_RaisesApiException()
		=> TestClient.ShouldFailAsync<TenableCloudClient>(
			(c, ct) => c.Platform.AgentTasks.UnlinkAsync(Selection(), ct),
			HttpStatusCode.Forbidden,
			"""{"error": "No agents you can manage"}""",
			"No agents you can manage");

	private static AgentBulkRequest Selection() => new()
	{
		Criteria = new AgentBulkCriteria { AllAgents = true },
		NotItems = [1, 2, "d59d1f5b-f775-4061-9e36-fae22ab7518f"]
	};

	private static AgentDirectiveBulkRequest RestartRequest() => new()
	{
		Criteria = new AgentBulkCriteria { AllAgents = true },
		NotItems = [1234],
		Directive = new AgentDirective { Type = AgentDirectiveType.Restart, Options = new AgentDirectiveOptions { Hard = true, Idle = true } }
	};
}
