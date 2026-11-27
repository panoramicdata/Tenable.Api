using System.Net;
using Tenable.Api.Enclave.Models;
using static Tenable.Api.Test.Support.EnclaveContainerSecurityTestKit;

namespace Tenable.Api.Test.Enclave;

public class EnclaveQueriesTests
{
	[Fact]
	public async Task ListTypes_ReadsTypes()
	{
		const string Response = """{"types": [{"name": "images"}, {"name": "vulns"}]}""";
		var call = await TestClient.CaptureAsync<TenableEnclaveClient>((c, ct) => c.Queries.ListTypesAsync(ct), Response);
		call.ShouldBe(HttpMethod.Get, Prefix + "query/types");

		var types = await ReadWhenReadOnlyAsync<TenableEnclaveClient, QueryTypeList>((c, ct) => c.Queries.ListTypesAsync(ct), Response);
		types.Types.Select(t => t.Name).Should().Equal("images", "vulns");
	}

	[Fact]
	public async Task GetType_EscapesNameAndReadsDefinition()
	{
		const string Response = """
			{"name": "images",
			 "properties": [{"name": "built_at", "type": "string", "format": "date-time", "sortable": true,
			   "operators": [{"name": "between", "type": "array", "format": "date-time", "pattern": "^.+$"}]}],
			 "aliases": [{"name": "severity", "properties": ["vulns_count", "risk_factor"]}]}
			""";
		var call = await TestClient.CaptureAsync<TenableEnclaveClient>((c, ct) => c.Queries.GetTypeAsync("a/b", ct), Response);
		call.ShouldBe(HttpMethod.Get, Prefix + "query/types/a%2Fb");

		var definition = await TestClient.ReadAsync<TenableEnclaveClient, QueryTypeDefinition>((c, ct) => c.Queries.GetTypeAsync("images", ct), Response);
		definition.Should().BeEquivalentTo(new QueryTypeDefinition
		{
			Name = "images",
			Properties =
			[
				new QueryProperty
				{
					Name = "built_at",
					Type = "string",
					Format = "date-time",
					Sortable = true,
					Operators = [new QueryOperator { Name = "between", Type = "array", Format = "date-time", Pattern = "^.+$" }]
				}
			],
			Aliases = [new QueryAlias { Name = "severity", Properties = ["vulns_count", "risk_factor"] }]
		});
	}

	[Fact]
	public Task NotFound_RaisesApiException()
		=> TestClient.ShouldFailAsync<TenableEnclaveClient>(
			(c, ct) => c.Queries.GetTypeAsync("nope", ct),
			HttpStatusCode.NotFound,
			"""{"message": "Unknown query type nope"}""",
			"Unknown query type nope");
}
