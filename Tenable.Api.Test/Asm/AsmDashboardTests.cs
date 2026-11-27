using System.Net;
using Tenable.Api.Asm.Models;
using static Tenable.Api.Test.Support.AsmAssetsTestKit;
using static Tenable.Api.Test.Support.RecordedCallAssertions;

namespace Tenable.Api.Test.Asm;

public class AsmDashboardTests
{
	private const string Response = """
		{"stats": {"domaincount": 4, "subdomaincount": 30, "total": 120, "hostcount": 90, "ipcount": 25},
		"aggregations": [{"column": "ipgeo.asn", "interval": "1d", "data": [{"name": "Example LLC", "value": 43560}]}]}
		""";

	[Fact]
	public async Task Get_PostsColumnsAndFilters()
	{
		var call = await TestClient.CaptureAsync<TenableAsmClient>((c, ct) => c.Dashboard.GetAsync("ipgeo.asn,bd.domain", true, Filters(), ct), Response);
		call.ShouldBe(HttpMethod.Post, "/api/1.0/dashboard", "?columns=ipgeo.asn%2Cbd.domain&hideNoneField=true", body: FiltersJson);

		var dashboard = await ReadWhenReadOnlyAsync<TenableAsmClient, Dashboard>((c, ct) => c.Dashboard.GetAsync("ipgeo.asn", null, [], ct), Response);
		dashboard.Stats.Should().BeEquivalentTo(new AssetStats { DomainCount = 4, SubdomainCount = 30, Total = 120, HostCount = 90, IpCount = 25 });
		var aggregation = dashboard.Aggregations.Should().ContainSingle().Subject;
		aggregation.Column.Should().Be("ipgeo.asn");
		aggregation.Interval.Should().Be("1d");
		aggregation.Buckets.Should().BeEquivalentTo([new DashboardBucket { Name = "Example LLC", Count = 43560 }]);

		var bare = await TestClient.CaptureAsync<TenableAsmClient>((c, ct) => c.Dashboard.GetAsync("ipgeo.asn", null, [], ct), Response);
		bare.ShouldBe(HttpMethod.Post, "/api/1.0/dashboard", "?columns=ipgeo.asn", body: "[]");
	}

	[Fact]
	public Task BadRequest_RaisesApiException()
		=> TestClient.ShouldFailAsync<TenableAsmClient>(
			(c, ct) => c.Dashboard.GetAsync("nope", null, [], ct),
			HttpStatusCode.BadRequest,
			"""{"code": "BAD_REQUEST", "message": "Unknown column"}""",
			"Unknown column");
}
