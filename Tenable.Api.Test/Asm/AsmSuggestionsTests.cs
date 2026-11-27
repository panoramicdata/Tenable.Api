using System.Net;
using Tenable.Api.Asm.Models;
using static Tenable.Api.Test.Support.RecordedCallAssertions;

namespace Tenable.Api.Test.Asm;

public class AsmSuggestionsTests
{
	private const string FilterJson = """[{"column":"created_at","type":"less than","value":"2","endLabel":"days ago"}]""";

	private static AsmFilter[] Filters() => [new() { Column = "created_at", Type = "less than", Value = "2", EndLabel = "days ago" }];

	[Fact]
	public async Task List_PostsFiltersAndReadsSuggestions()
	{
		const string Response = """
			{"suggestions": [{"id": 8, "suggestion_text": "example.org", "suggestion_type": "domain",
			"suggestion_details": {"rules": [{"rule": "same-registrant", "description": "Same registrant"}]},
			"created_at": "2026-11-01T10:00:00Z", "deleted_at": "2026-11-03T10:00:00Z"}], "total": 1}
			""";
		var options = new SuggestionListOptions { Offset = 10, SortBy = "created_at", SortAscending = false };
		var call = await TestClient.CaptureAsync<TenableAsmClient>((c, ct) => c.Suggestions.ListAsync(25, true, options, Filters(), ct), Response);
		call.ShouldBe(HttpMethod.Post, "/api/1.0/suggestions/list", "?limit=25&is_archived=true&offset=10&sortby=created_at&sortorder=false", body: FilterJson);

		var list = await ReadWhenReadOnlyAsync<TenableAsmClient, SuggestionList>((c, ct) => c.Suggestions.ListAsync(25, false, null, [], ct), Response);
		list.Total.Should().Be(1);
		list.Suggestions.Should().ContainSingle().Which.Should().BeEquivalentTo(new Suggestion
		{
			Id = 8,
			Text = "example.org",
			Type = "domain",
			Details = new SuggestionDetails { Rules = [new SuggestionRule { Rule = "same-registrant", Description = "Same registrant" }] },
			CreatedAt = new DateTimeOffset(2026, 11, 1, 10, 0, 0, TimeSpan.Zero),
			DeletedAt = new DateTimeOffset(2026, 11, 3, 10, 0, 0, TimeSpan.Zero)
		});
	}

	[Fact]
	public async Task Count_PostsFilters()
	{
		var call = await TestClient.CaptureAsync<TenableAsmClient>((c, ct) => c.Suggestions.CountAsync(false, Filters(), ct), """{"count": 4}""");
		call.ShouldBe(HttpMethod.Post, "/api/1.0/suggestions/count", "?is_archived=false", body: FilterJson);

		var count = await ReadWhenReadOnlyAsync<TenableAsmClient, SuggestionCount>((c, ct) => c.Suggestions.CountAsync(false, [], ct), """{"count": 4}""");
		count.Count.Should().Be(4);
	}

	[Fact]
	public async Task Accept_PostsIdsAndFilters()
	{
		var request = new SuggestionAcceptRequest { InventoryId = 2, Ids = [], Filters = Filters() };
		var call = await TestClient.CaptureAsync<TenableAsmClient>((c, ct) => c.Suggestions.AcceptAsync(request, ct), """{"accepted": 3}""");
		call.ShouldBe(HttpMethod.Post, "/api/1.0/suggestions/accept", body: $$"""{"inventory_id":2,"ids":[],"filters":{{FilterJson}}}""");

		var result = await TestClient.ReadAsync<TenableAsmClient, SuggestionDecisionResult>((c, ct) => c.Suggestions.AcceptAsync(request, ct), """{"accepted": 3}""");
		result.Accepted.Should().Be(3);
	}

	[Fact]
	public async Task Decline_PostsIds()
	{
		var request = new SuggestionDecisionRequest { Ids = [8, 9] };
		var call = await TestClient.CaptureAsync<TenableAsmClient>((c, ct) => c.Suggestions.DeclineAsync(request, ct), """{"declined": 2}""");
		call.ShouldBe(HttpMethod.Post, "/api/1.0/suggestions/decline", body: """{"ids":[8,9]}""");

		var result = await TestClient.ReadAsync<TenableAsmClient, SuggestionDecisionResult>((c, ct) => c.Suggestions.DeclineAsync(request, ct), """{"declined": 2}""");
		result.Declined.Should().Be(2);
	}

	[Fact]
	public async Task Writes_AreRefusedWhenReadOnly()
	{
		await ShouldBeRefusedWhenReadOnlyAsync<TenableAsmClient>((c, ct) => c.Suggestions.AcceptAsync(new SuggestionAcceptRequest { Ids = [8] }, ct), "POST", "suggestions/accept");
		await ShouldBeRefusedWhenReadOnlyAsync<TenableAsmClient>((c, ct) => c.Suggestions.DeclineAsync(new SuggestionDecisionRequest { Ids = [8] }, ct), "POST", "suggestions/decline");
	}

	[Fact]
	public Task NotFound_RaisesApiException()
		=> TestClient.ShouldFailAsync<TenableAsmClient>(
			(c, ct) => c.Suggestions.CountAsync(true, [], ct),
			HttpStatusCode.NotFound,
			"""{"code": "NOT_FOUND", "message": "Inventory not found"}""",
			"Inventory not found");
}
