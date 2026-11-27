using System.Net;
using Tenable.Api.Asm.Models;
using static Tenable.Api.Test.Support.AsmAssetsTestKit;
using static Tenable.Api.Test.Support.RecordedCallAssertions;

namespace Tenable.Api.Test.Asm;

public class AsmSubscriptionsTests
{
	private const string NotificationsJson = """[{"type":"email","email":"soc@example.com","enabled":true},{"type":"slack","webhookUrl":"https://hooks.example.com/x","enabled":false}]""";

	private const string PageJson = $$"""{{{PageFieldsJson}}}""";

	private static SubscriptionNotification[] Notifications() =>
	[
		new() { Type = SubscriptionNotificationType.Email, Email = "soc@example.com", Enabled = true },
		new() { Type = SubscriptionNotificationType.Slack, WebhookUrl = "https://hooks.example.com/x", Enabled = false }
	];

	[Fact]
	public async Task List_ReadsSubscriptions()
	{
		const string Response = $$"""
			[{"id": 4, "template_id": 1, "name": "New hosts", "filters": {{FiltersJson}}, "description": "d", "updated_at": "2026-11-01T10:00:00Z",
			"currentAssetCount": 12, "notifications": {{NotificationsJson}}}]
			""";
		var call = await TestClient.CaptureAsync<TenableAsmClient>((c, ct) => c.Subscriptions.ListAsync(ct), Response);
		call.ShouldBe(HttpMethod.Get, "/api/1.0/smartfolders");

		var list = await ReadWhenReadOnlyAsync<TenableAsmClient, IReadOnlyList<Subscription>>((c, ct) => c.Subscriptions.ListAsync(ct), Response);
		list.Should().ContainSingle().Which.Should().BeEquivalentTo(new Subscription
		{
			Id = 4,
			TemplateId = 1,
			Name = "New hosts",
			Filters = Filters(),
			Description = "d",
			UpdatedAt = new DateTimeOffset(2026, 11, 1, 10, 0, 0, TimeSpan.Zero),
			CurrentAssetCount = 12,
			Notifications = Notifications()
		});
	}

	[Fact]
	public async Task GetAssets_ReadsPage()
	{
		var call = await TestClient.CaptureAsync<TenableAsmClient>((c, ct) => c.Subscriptions.GetAssetsAsync(4, 50, PageOptions(), ct), PageJson);
		call.ShouldBe(HttpMethod.Get, "/api/1.0/smartfolder/4", PageQuery);

		var page = await ReadWhenReadOnlyAsync<TenableAsmClient, AssetPage>((c, ct) => c.Subscriptions.GetAssetsAsync(4, 50, null, ct), PageJson);
		page.ShouldMatchPageFields();
	}

	[Fact]
	public async Task GetRecentAssets_SendsPaging()
	{
		var call = await TestClient.CaptureAsync<TenableAsmClient>((c, ct) => c.Subscriptions.GetRecentAssetsAsync(4, 50, PageOptions(), ct), PageJson);
		call.ShouldBe(HttpMethod.Get, "/api/1.0/smartfolder/4/recent", PageQuery);

		var bare = await TestClient.CaptureAsync<TenableAsmClient>((c, ct) => c.Subscriptions.GetRecentAssetsAsync(4, 5, null, ct), PageJson);
		bare.ShouldBe(HttpMethod.Get, "/api/1.0/smartfolder/4/recent", "?limit=5");
	}

	[Fact]
	public async Task GetHistory_ReadsDays()
	{
		const string Response = """{"history": [{"smartfolderday": "2026-11-01T00:00:00Z", "added": 3, "removed": 1, "sum": 12}]}""";
		var call = await TestClient.CaptureAsync<TenableAsmClient>((c, ct) => c.Subscriptions.GetHistoryAsync(4, ct), Response);
		call.ShouldBe(HttpMethod.Get, "/api/1.0/smartfolder/4/history");

		var history = await TestClient.ReadAsync<TenableAsmClient, SubscriptionHistory>((c, ct) => c.Subscriptions.GetHistoryAsync(4, ct), Response);
		history.Days.Should().BeEquivalentTo([new SubscriptionHistoryDay { Day = new DateTimeOffset(2026, 11, 1, 0, 0, 0, TimeSpan.Zero), Added = 3, Removed = 1, Total = 12 }]);
	}

	[Fact]
	public async Task Create_PostsSubscription()
	{
		var request = new SubscriptionCreateRequest
		{
			TemplateId = 1,
			Name = "New hosts",
			CurrentAssetCount = 12,
			Filters = Filters(),
			Extra = new SubscriptionExtra
			{
				Columns = ["id"],
				View = "table",
				GroupByType = "id",
				Details = "d",
				ExploitCost = 1.5,
				FixCost = 2.5,
				ExploitLikelihood = 0.25,
				ExploitationDuration = 3,
				Severity = SubscriptionSeverity.High
			}
		};
		const string Extra = """{"columns":["id"],"view":"table","groupByType":"id","details":"d","exploit_cost":1.5,"fix_cost":2.5,"exploit_likelihood":0.25,"exploitation_duration":3,"severity":"HIGH"}""";
		var call = await TestClient.CaptureAsync<TenableAsmClient>((c, ct) => c.Subscriptions.CreateAsync(request, ct), """{"id": 4, "name": "New hosts"}""");
		call.ShouldBe(HttpMethod.Post, "/api/1.0/smartfolder/create", body: $$"""{"template_id":1,"name":"New hosts","currentAssetCount":12,"filters":{{FiltersJson}},"extra":{{Extra}}}""");

		var created = await TestClient.ReadAsync<TenableAsmClient, Subscription>((c, ct) => c.Subscriptions.CreateAsync(request, ct), """{"id": 4, "name": "New hosts"}""");
		created.Id.Should().Be(4);
		created.Name.Should().Be("New hosts");
	}

	[Fact]
	public async Task Update_PostsChanges()
	{
		var request = new SubscriptionUpdateRequest { Name = "Hosts", Description = "d", Notifications = Notifications(), Filters = Filters(), Extra = new SubscriptionExtra { View = "table" } };
		var call = await TestClient.CaptureAsync<TenableAsmClient>((c, ct) => c.Subscriptions.UpdateAsync(4, request, ct), """{"affectedRows": 1}""");
		call.ShouldBe(HttpMethod.Post, "/api/1.0/smartfolder/4/edit", body: $$$"""{"name":"Hosts","description":"d","notifications":{{{NotificationsJson}}},"filters":{{{FiltersJson}}},"extra":{"view":"table"}}""");

		var result = await TestClient.ReadAsync<TenableAsmClient, RowsResult>((c, ct) => c.Subscriptions.UpdateAsync(4, request, ct), """{"affectedRows": 1}""");
		result.AffectedRows.Should().Be(1);
	}

	[Fact]
	public async Task UpdateMany_PostsNotifications()
	{
		var request = new SubscriptionBulkUpdateRequest { Ids = [4, 5], Update = new SubscriptionBulkUpdate { Notifications = Notifications() } };
		var call = await TestClient.CaptureAsync<TenableAsmClient>((c, ct) => c.Subscriptions.UpdateManyAsync(request, ct), """{"affectedRows": 2}""");
		call.ShouldBe(HttpMethod.Post, "/api/1.0/smartfolders/bulkedit", body: $$$"""{"ids":[4,5],"update":{"notifications":{{{NotificationsJson}}}}}""");
	}

	[Fact]
	public async Task Delete_PostsToSubscription()
	{
		var call = await TestClient.CaptureAsync<TenableAsmClient>((c, ct) => c.Subscriptions.DeleteAsync(4, ct), """{"numberOfRowsDeleted": 1}""");
		call.ShouldBe(HttpMethod.Post, "/api/1.0/smartfolder/4/delete");
	}

	[Fact]
	public async Task DeleteMany_PostsIds()
	{
		var request = new SubscriptionIdsRequest { Ids = [4, 5] };
		var call = await TestClient.CaptureAsync<TenableAsmClient>((c, ct) => c.Subscriptions.DeleteManyAsync(request, ct), """{"numberOfRowsDeleted": 2}""");
		call.ShouldBe(HttpMethod.Post, "/api/1.0/smartfolders/bulkdelete", body: """{"ids":[4,5]}""");

		var result = await TestClient.ReadAsync<TenableAsmClient, RowsResult?>((c, ct) => c.Subscriptions.DeleteManyAsync(request, ct), """{"numberOfRowsDeleted": 2}""");
		result!.NumberOfRowsDeleted.Should().Be(2);

		var stub = new StubHandler();
		stub.Enqueue(HttpStatusCode.NoContent, "");
		using var client = TestClient.Create<TenableAsmClient>(stub);
		var none = await client.Subscriptions.DeleteManyAsync(request, TestContext.Current.CancellationToken);
		none.Should().BeNull("Tenable answers 204 when nothing was deleted");
	}

	[Fact]
	public async Task Writes_AreRefusedWhenReadOnly()
	{
		await ShouldBeRefusedWhenReadOnlyAsync<TenableAsmClient>((c, ct) => c.Subscriptions.CreateAsync(new SubscriptionCreateRequest { Name = "x", CurrentAssetCount = 0, Filters = [] }, ct), "POST", "smartfolder/create");
		await ShouldBeRefusedWhenReadOnlyAsync<TenableAsmClient>((c, ct) => c.Subscriptions.UpdateAsync(4, new SubscriptionUpdateRequest(), ct), "POST", "smartfolder/4/edit");
		await ShouldBeRefusedWhenReadOnlyAsync<TenableAsmClient>((c, ct) => c.Subscriptions.UpdateManyAsync(new SubscriptionBulkUpdateRequest { Ids = [4], Update = new SubscriptionBulkUpdate() }, ct), "POST", "smartfolders/bulkedit");
		await ShouldBeRefusedWhenReadOnlyAsync<TenableAsmClient>((c, ct) => c.Subscriptions.DeleteAsync(4, ct), "POST", "smartfolder/4/delete");
		await ShouldBeRefusedWhenReadOnlyAsync<TenableAsmClient>((c, ct) => c.Subscriptions.DeleteManyAsync(new SubscriptionIdsRequest { Ids = [4] }, ct), "POST", "smartfolders/bulkdelete");
	}

	[Fact]
	public Task NotFound_RaisesApiException()
		=> TestClient.ShouldFailAsync<TenableAsmClient>(
			(c, ct) => c.Subscriptions.GetHistoryAsync(99, ct),
			HttpStatusCode.NotFound,
			"""{"code": "NOT_FOUND", "message": "Subscription not found"}""",
			"Subscription not found");
}
