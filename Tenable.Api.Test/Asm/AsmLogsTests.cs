using System.Net;
using Tenable.Api.Asm.Models;
using static Tenable.Api.Test.Support.AsmAssetsTestKit;
using static Tenable.Api.Test.Support.RecordedCallAssertions;

namespace Tenable.Api.Test.Asm;

public class AsmLogsTests
{
	private const string Response = """
		{"list": [{"id": "3fa85f64-5717-4562-b3fc-2c963f66afa6", "action": "source.add", "target": "example.com", "actor": "Analyst",
		"actor_id": 5, "inventory_id": 2, "description_values": "example.com", "created_at": "2026-11-02T08:30:00Z"}], "total": 1}
		""";

	[Fact]
	public async Task List_PostsFiltersAndReadsLogs()
	{
		var options = new UserActionLogOptions { ActorId = 5, Offset = 10, Limit = 20 };
		var call = await TestClient.CaptureAsync<TenableAsmClient>((c, ct) => c.Logs.ListAsync(options, Filters(), ct), Response);
		call.ShouldBe(HttpMethod.Post, "/api/1.0/user-action-logs", "?actor_id=5&offset=10&limit=20", body: FiltersJson);

		var bare = await TestClient.CaptureAsync<TenableAsmClient>((c, ct) => c.Logs.ListAsync(null, [], ct), Response);
		bare.ShouldBe(HttpMethod.Post, "/api/1.0/user-action-logs", body: "[]");

		var logs = await ReadWhenReadOnlyAsync<TenableAsmClient, UserActionLogList>((c, ct) => c.Logs.ListAsync(null, [], ct), Response);
		logs.Total.Should().Be(1);
		logs.Items.Should().ContainSingle().Which.Should().BeEquivalentTo(new UserActionLog
		{
			Id = Guid.Parse("3fa85f64-5717-4562-b3fc-2c963f66afa6"),
			Action = "source.add",
			Target = "example.com",
			Actor = "Analyst",
			ActorId = 5,
			InventoryId = 2,
			DescriptionValues = "example.com",
			CreatedAt = new DateTimeOffset(2026, 11, 2, 8, 30, 0, TimeSpan.Zero)
		});
	}

	[Fact]
	public Task Unauthorized_RaisesApiException()
		=> TestClient.ShouldFailAsync<TenableAsmClient>(
			(c, ct) => c.Logs.ListAsync(null, [], ct),
			HttpStatusCode.Unauthorized,
			"""{"code": "UNAUTHORIZED", "message": "Invalid API key"}""",
			"Invalid API key");
}
