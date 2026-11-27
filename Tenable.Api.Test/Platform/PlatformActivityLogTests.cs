using System.Net;
using Tenable.Api.Platform.Models.ActivityLog;
using Tenable.Api.Platform.Models.Paging;

namespace Tenable.Api.Test.Platform;

public class PlatformActivityLogTests
{
	private const string PageJson = """
		{"events": [
			{"id": "a4e9177aa45c48c9d46a2f24c5f97b24", "action": "user.authenticate.password", "crud": "u", "is_failure": true,
			"received": "2025-12-31T23:09:40Z", "description": "Login failed", "actor": {"id": "da1499fd-afdb-4fb9-bfb6-9defec2f0f09", "name": "user2@example.com"},
			"is_anonymous": null, "target": {"id": "da1499fd-afdb-4fb9-bfb6-9defec2f0f09", "name": "user2@example.com", "type": "User"},
			"fields": [{"key": "message", "value": "Invalid credentials."}, {"key": "X-Forwarded-For", "value": "192.0.2.57"}]},
			{"id": "9ed34e87d3474ff985759d14ss703e4c", "action": "session.create", "crud": "c", "is_failure": false, "received": "2025-12-31T23:33:01Z",
			"description": null, "actor": {"id": null, "name": null}, "is_anonymous": true, "target": {"id": "bcce340", "name": null, "type": "Session"}, "fields": null}],
		"pagination": {"offset": 0, "limit": 50, "count": 2, "total": 64}}
		""";

	[Fact]
	public async Task List_SendsRepeatedFiltersAndOptions()
	{
		var options = new PlatformFilteredListOptions
		{
			Filters = ["date.gte:2025-12-30", "action.eq:audit.log.view"],
			FilterType = "or",
			Limit = 5000,
			Offset = 10,
			Sort = "received:desc"
		};
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.ActivityLog.ListAsync(options, ct), PageJson);
		call.ShouldBe(HttpMethod.Get, "/audit-log/v1/events", "?f=date.gte%3A2025-12-30&f=action.eq%3Aaudit.log.view&ft=or&limit=5000&offset=10&sort=received%3Adesc");
	}

	[Fact]
	public async Task List_WithoutOptions_SendsNoQueryAndReadsEvents()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.ActivityLog.ListAsync(null, ct), PageJson);
		call.ShouldBe(HttpMethod.Get, "/audit-log/v1/events");

		var page = await ReadWhenReadOnlyAsync<TenableCloudClient, ActivityEventPage>((c, ct) => c.Platform.ActivityLog.ListAsync(null, ct), PageJson);
		page.Pagination.Should().BeEquivalentTo(new ActivityLogPagination { Offset = 0, Limit = 50, Count = 2, Total = 64 });
		page.Events.Should().HaveCount(2);
		page.Events[0].Should().BeEquivalentTo(new ActivityEvent
		{
			Id = "a4e9177aa45c48c9d46a2f24c5f97b24",
			Action = "user.authenticate.password",
			Crud = "u",
			IsFailure = true,
			Received = new DateTimeOffset(2025, 12, 31, 23, 9, 40, TimeSpan.Zero),
			Description = "Login failed",
			Actor = new ActivityActor { Id = "da1499fd-afdb-4fb9-bfb6-9defec2f0f09", Name = "user2@example.com" },
			IsAnonymous = null,
			Target = new ActivityTarget { Id = "da1499fd-afdb-4fb9-bfb6-9defec2f0f09", Name = "user2@example.com", Type = "User" },
			Fields = [new ActivityField { Key = "message", Value = "Invalid credentials." }, new ActivityField { Key = "X-Forwarded-For", Value = "192.0.2.57" }]
		});
		page.Events[1].IsAnonymous.Should().BeTrue();
		page.Events[1].Actor!.Id.Should().BeNull();
		page.Events[1].Fields.Should().BeEmpty("a null list keeps its empty default");
	}

	[Fact]
	public Task Forbidden_RaisesApiException()
		=> TestClient.ShouldFailAsync<TenableCloudClient>(
			(c, ct) => c.Platform.ActivityLog.ListAsync(null, ct),
			HttpStatusCode.Forbidden,
			"""{"error": "Forbidden"}""",
			"Forbidden");
}
