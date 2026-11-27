using System.Net;
using Tenable.Api.Platform.Models.Agents;
using static Tenable.Api.Test.Support.PlatformExclusionsTestKit;

namespace Tenable.Api.Test.Platform;

public class PlatformAgentExclusionsTests
{
	private const string Base = "/scanners/null/agents/exclusions";

	private static readonly string ExclusionJson = $$"""
		{"description": "Router scan exclusion", "name": "Routers", "uuid": "152de080-fb23-4351-8ab0-6a1fb8624039", "creation_date": 1732930607,
		"last_modification_date": 1732930608, "id": 124234, "core_updates_blocked": true, "schedule": {{ScheduleJson}}}
		""";

	[Fact]
	public async Task List_GetsAndReadsExclusions()
	{
		var json = $$"""{"exclusions": [{{ExclusionJson}}]}""";
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.AgentExclusions.ListAsync(ct), json);
		call.ShouldBe(HttpMethod.Get, Base);

		var list = await ReadWhenReadOnlyAsync<TenableCloudClient, AgentExclusionList>((c, ct) => c.Platform.AgentExclusions.ListAsync(ct), json);
		list.Exclusions.Should().ContainSingle().Which.Should().BeEquivalentTo(ExpectedExclusion());
	}

	[Fact]
	public async Task Create_PostsExclusion()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.AgentExclusions.CreateAsync(Request(), ct), ExclusionJson);
		call.ShouldBe(HttpMethod.Post, Base, body: $$"""{"name":"Routers","description":"Router scan exclusion","schedule":{{ScheduleBody}}}""");

		var created = await TestClient.ReadAsync<TenableCloudClient, AgentExclusion>((c, ct) => c.Platform.AgentExclusions.CreateAsync(Request(), ct), ExclusionJson);
		created.Should().BeEquivalentTo(ExpectedExclusion());
	}

	[Fact]
	public async Task Get_GetsExclusion()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.AgentExclusions.GetAsync(124234, ct), ExclusionJson);
		call.ShouldBe(HttpMethod.Get, $"{Base}/124234");

		var exclusion = await TestClient.ReadAsync<TenableCloudClient, AgentExclusion>((c, ct) => c.Platform.AgentExclusions.GetAsync(124234, ct), ExclusionJson);
		exclusion.CoreUpdatesBlocked.Should().BeTrue();
	}

	[Fact]
	public async Task Update_PutsExclusion()
	{
		var request = new AgentExclusionRequest { Name = "Routers", Schedule = Schedule() };
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.AgentExclusions.UpdateAsync(124234, request, ct), ExclusionJson);
		call.ShouldBe(HttpMethod.Put, $"{Base}/124234", body: $$"""{"name":"Routers","schedule":{{ScheduleBody}}}""");
	}

	[Fact]
	public async Task Delete_DeletesExclusion()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.AgentExclusions.DeleteAsync(124234, ct), "{}");
		call.ShouldBe(HttpMethod.Delete, $"{Base}/124234");
	}

	[Fact]
	public async Task Writes_AreRefusedWhenReadOnly()
	{
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.Platform.AgentExclusions.CreateAsync(Request(), ct), "POST", Base);
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.Platform.AgentExclusions.UpdateAsync(1, Request(), ct), "PUT", $"{Base}/1");
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.Platform.AgentExclusions.DeleteAsync(1, ct), "DELETE", $"{Base}/1");
	}

	[Fact]
	public Task BadRequest_RaisesApiException()
		=> TestClient.ShouldFailAsync<TenableCloudClient>(
			(c, ct) => c.Platform.AgentExclusions.CreateAsync(Request(), ct),
			HttpStatusCode.BadRequest,
			"""{"error": "Invalid schedule"}""",
			"Invalid schedule");

	private static AgentExclusionRequest Request() => new() { Name = "Routers", Description = "Router scan exclusion", Schedule = Schedule() };

	private static AgentExclusion ExpectedExclusion() => new()
	{
		Description = "Router scan exclusion",
		Name = "Routers",
		Uuid = "152de080-fb23-4351-8ab0-6a1fb8624039",
		CreationDate = DateTimeOffset.FromUnixTimeSeconds(1732930607),
		LastModificationDate = DateTimeOffset.FromUnixTimeSeconds(1732930608),
		Id = 124234,
		CoreUpdatesBlocked = true,
		Schedule = Schedule()
	};
}
