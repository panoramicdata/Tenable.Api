using System.Net;
using static Tenable.Api.Test.Support.IdentityExposureTestKit;
using static Tenable.Api.Test.Support.RecordedCallAssertions;

namespace Tenable.Api.Test.IdentityExposure;

public class IdentityExposureTopologyTests
{
	[Fact]
	public async Task Get_SendsProfileAndReadsTopology()
	{
		const string Json = """
			{"infrastructures": [{"uid": "forest-1", "name": "example.com", "known": true, "directories": [{"uid": "domain-3", "name": "amer.example.com", "known": true, "id": 3}]}],
			"trusts": [{"from": "domain-3", "to": "domain-9", "hazardLevel": "dangerous", "attributes": ["FOREST_TRANSITIVE"]}]}
			""";
		var call = await CaptureIeAsync((c, ct) => c.Topology.GetAsync(1, ct), Json);
		call.ShouldBe(HttpMethod.Get, "/api/profiles/1/topology");

		var topology = await ReadMappedAsync((c, ct) => c.Topology.GetAsync(1, ct), Json);
		topology.Infrastructures.Should().ContainSingle().Which.Directories.Should().ContainSingle().Which.Id.Should().Be(3);
		topology.Trusts.Should().ContainSingle().Which.HazardLevel.Should().Be("dangerous");
	}

	[Fact]
	public Task Get_Forbidden_RaisesApiException()
		=> ShouldFailIeAsync((c, ct) => c.Topology.GetAsync(1, ct), HttpStatusCode.Forbidden, "Missing permission read:topology");
}
