using System.Net;
using System.Text.Json;
using Tenable.Api.Platform.Models.Queries;
using Tenable.Api.Platform.Models.RecastRules;

namespace Tenable.Api.Test.Platform;

public class PlatformRecastRulesTests
{
	private static readonly string[] Cves = ["CVE-2015-9876"];

	private const string RuleId = "810207f8-a9de-4bc8-8b7c-3f149b12ec94";

	private const string RuleJson = """
		{"rule_value": {"action": "RECAST", "false_positive": false, "severity": "LOW", "original_severity": "MEDIUM", "comment": "c", "compliance_result": "PASSED"},
		 "rule_name": "test1", "description": "description1", "rule_id": "810207f8-a9de-4bc8-8b7c-3f149b12ec94",
		 "container_id": "1cb2b875-1dc7-4fdc-98ef-527b41be853c", "created_by": "f9975077-7f1e-4be4-b2e4-e1171d17af1a",
		 "updated_by": "f9975077-7f1e-4be4-b2e4-e1171d17af1b", "created_at": "2026-08-26T19:11:32Z", "updated_at": "2026-08-27T19:11:32Z",
		 "last_processed_at": "2026-08-28T19:11:32Z", "expires_at": "2026-11-15T23:42:45Z", "resource_type": "HOST",
		 "filter": {"and": [{"property": "port", "operator": "eq", "value": 8080}], "or": [{"property": "definition.cve", "operator": "eq", "value": ["CVE-2015-9876"]}]},
		 "disabled_details": {"disabled": true, "disabled_at": "2026-11-19T00:06:00Z", "disabled_by": "5aeac72a-1635-4138-b13d-7dc0512e604c", "disabled_reason": "Paused"}}
		""";

	[Fact]
	public async Task Create_PostsRuleAndReadsIt()
	{
		var request = new RecastRuleRequest
		{
			RuleName = "R1",
			Description = "d",
			ResourceType = "HOST",
			RuleValue = new RecastRuleValue { Action = "RECAST", Severity = "LOW", OriginalSeverity = "NONE" },
			Filter = new ConditionGroup { And = [new Condition { Property = "definition.cve", Operator = "eq", Value = JsonSerializer.SerializeToElement(Cves) }] },
			ExpiresAt = new DateTimeOffset(2026, 11, 15, 23, 42, 45, TimeSpan.Zero),
			DisabledDetails = new RecastRuleDisabledDetails { Disabled = false, DisabledReason = "r" }
		};
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.RecastRules.CreateAsync(request, ct), RuleJson);
		call.ShouldBe(HttpMethod.Post, "/v1/recast/rules", body: """{"resource_type":"HOST","rule_value":{"action":"RECAST","original_severity":"NONE","severity":"LOW"},"rule_name":"R1","description":"d","expires_at":"2026-11-15T23:42:45Z","disabled_details":{"disabled":false,"disabled_reason":"r"},"filter":{"and":[{"property":"definition.cve","operator":"eq","value":["CVE-2015-9876"]}]}}""");

		var rule = await TestClient.ReadAsync<TenableCloudClient, RecastRule>((c, ct) => c.Platform.RecastRules.CreateAsync(request, ct), RuleJson);
		ShouldBeTestRule(rule);
	}

	[Fact]
	public async Task GetUpdateAndDelete_AddressRule()
	{
		var get = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.RecastRules.GetAsync(RuleId, ct), RuleJson);
		get.ShouldBe(HttpMethod.Get, "/v1/recast/rules/" + RuleId);
		ShouldBeTestRule(await ReadWhenReadOnlyAsync<TenableCloudClient, RecastRule>((c, ct) => c.Platform.RecastRules.GetAsync(RuleId, ct), RuleJson));

		var request = new RecastRuleRequest { ResourceType = "WEBAPP", RuleValue = new RecastRuleValue { Action = "ACCEPT", FalsePositive = true, Comment = "fp" } };
		var update = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.RecastRules.UpdateAsync(RuleId, request, ct), RuleJson);
		update.ShouldBe(HttpMethod.Put, "/v1/recast/rules/" + RuleId, body: """{"resource_type":"WEBAPP","rule_value":{"action":"ACCEPT","comment":"fp","false_positive":true}}""");

		var delete = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.RecastRules.DeleteAsync(RuleId, ct), "{}");
		delete.ShouldBe(HttpMethod.Delete, "/v1/recast/rules/" + RuleId);
	}

	[Fact]
	public async Task ListFilters_ReadsFilters()
	{
		const string Response = """
			[{"name": "DEFINITION_ID", "search_value": "definition.id", "property_target": "FINDINGS", "search_only": false, "searchOnly": true,
			  "conditions": [{"name": "OPTIONAL_AND_EQ", "required": false, "operators": ["eq", "neq"], "resource_type": "HOST"}]}]
			""";
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.RecastRules.ListFiltersAsync(ct), Response);
		call.ShouldBe(HttpMethod.Get, "/v1/recast/rules/filters");

		var filters = await TestClient.ReadAsync<TenableCloudClient, IReadOnlyList<RecastRuleFilter>>((c, ct) => c.Platform.RecastRules.ListFiltersAsync(ct), Response);
		filters.Should().ContainSingle().Which.Should().BeEquivalentTo(new RecastRuleFilter
		{
			Name = "DEFINITION_ID",
			SearchValue = "definition.id",
			PropertyTarget = "FINDINGS",
			SearchOnly = false,
			SearchOnlyCamelCase = true,
			Conditions = [new RecastRuleFilterCondition { Name = "OPTIONAL_AND_EQ", Required = false, Operators = ["eq", "neq"], ResourceType = "HOST" }]
		});
	}

	[Fact]
	public async Task Search_PostsQueryAndIsAllowedWhenReadOnly()
	{
		var response = $$"""{"rules": [{{RuleJson}}], "pagination": {"total": 1, "limit": 200, "next": "n2"} }""";
		var request = new RecastRuleSearchRequest
		{
			ResourceType = ["HOST"],
			Filter = new ConditionGroup { Or = [new Condition { Property = "original_severity", Operator = "eq", Value = JsonSerializer.SerializeToElement("CRITICAL") }] },
			Limit = 200,
			Sort = [new RecastRuleSort { Property = "severity", Order = "asc" }],
			Next = "n1"
		};
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.RecastRules.SearchAsync(request, ct), response);
		call.ShouldBe(HttpMethod.Post, "/v1/recast/rules/search", body: """{"resource_type":["HOST"],"filter":{"or":[{"property":"original_severity","operator":"eq","value":"CRITICAL"}]},"limit":200,"sort":[{"property":"severity","order":"asc"}],"next":"n1"}""");

		var page = await ReadWhenReadOnlyAsync<TenableCloudClient, RecastRulePage>((c, ct) => c.Platform.RecastRules.SearchAsync(new RecastRuleSearchRequest(), ct), response);
		page.Pagination.Should().BeEquivalentTo(new RecastRulePagination { Total = 1, Limit = 200, Next = "n2" });
		ShouldBeTestRule(page.Rules.Should().ContainSingle().Subject);
	}

	[Fact]
	public async Task Writes_AreRefusedWhenReadOnly()
	{
		var request = new RecastRuleRequest { ResourceType = "HOST", RuleValue = new RecastRuleValue { Action = "RECAST" } };
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.Platform.RecastRules.CreateAsync(request, ct), "POST", "v1/recast/rules");
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.Platform.RecastRules.UpdateAsync(RuleId, request, ct), "PUT", "v1/recast/rules/" + RuleId);
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.Platform.RecastRules.DeleteAsync(RuleId, ct), "DELETE", "v1/recast/rules/" + RuleId);
	}

	[Fact]
	public Task BadRequest_RaisesApiException()
		=> TestClient.ShouldFailAsync<TenableCloudClient>(
			(c, ct) => c.Platform.RecastRules.SearchAsync(new RecastRuleSearchRequest(), ct),
			HttpStatusCode.BadRequest,
			"""{"message": "Invalid filter"}""",
			"Invalid filter");

	private static void ShouldBeTestRule(RecastRule rule)
	{
		rule.Filter!.And!.Should().ContainSingle().Which.Value!.Value.GetInt32().Should().Be(8080);
		rule.Filter.Or!.Should().ContainSingle().Which.Value!.Value[0].GetString().Should().Be("CVE-2015-9876");
		rule.Should().BeEquivalentTo(
			new RecastRule
			{
				RuleValue = new RecastRuleValue { Action = "RECAST", FalsePositive = false, Severity = "LOW", OriginalSeverity = "MEDIUM", Comment = "c", ComplianceResult = "PASSED" },
				RuleName = "test1",
				Description = "description1",
				RuleId = RuleId,
				ContainerId = "1cb2b875-1dc7-4fdc-98ef-527b41be853c",
				CreatedBy = "f9975077-7f1e-4be4-b2e4-e1171d17af1a",
				UpdatedBy = "f9975077-7f1e-4be4-b2e4-e1171d17af1b",
				CreatedAt = new DateTimeOffset(2026, 8, 26, 19, 11, 32, TimeSpan.Zero),
				UpdatedAt = new DateTimeOffset(2026, 8, 27, 19, 11, 32, TimeSpan.Zero),
				LastProcessedAt = new DateTimeOffset(2026, 8, 28, 19, 11, 32, TimeSpan.Zero),
				ExpiresAt = new DateTimeOffset(2026, 11, 15, 23, 42, 45, TimeSpan.Zero),
				ResourceType = "HOST",
				DisabledDetails = new RecastRuleDisabledDetails
				{
					Disabled = true,
					DisabledAt = new DateTimeOffset(2026, 11, 19, 0, 6, 0, TimeSpan.Zero),
					DisabledBy = "5aeac72a-1635-4138-b13d-7dc0512e604c",
					DisabledReason = "Paused"
				}
			},
			o => o.Excluding(r => r.Filter));
		rule.Filter.And![0].Property.Should().Be("port");
		rule.Filter.And![0].Operator.Should().Be("eq");
	}
}
