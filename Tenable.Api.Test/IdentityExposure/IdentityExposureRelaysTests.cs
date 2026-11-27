using System.Net;
using static Tenable.Api.Test.Support.IdentityExposureTestKit;
using static Tenable.Api.Test.Support.RecordedCallAssertions;

namespace Tenable.Api.Test.IdentityExposure;

public class IdentityExposureRelaysTests
{
	[Fact]
	public async Task GetLinkingKey_SendsGetAndReadsKey()
	{
		const string Json = """{"linkingKey": "fake-linking-key"}""";
		var call = await CaptureIeAsync((c, ct) => c.Relays.GetLinkingKeyAsync(ct), Json);
		call.ShouldBe(HttpMethod.Get, "/api/relays/linking-key");

		var key = await ReadMappedAsync((c, ct) => c.Relays.GetLinkingKeyAsync(ct), Json);
		key.LinkingKey.Should().Be("fake-linking-key");
	}

	[Fact]
	public Task GetLinkingKey_Forbidden_RaisesApiException()
		=> ShouldFailIeAsync((c, ct) => c.Relays.GetLinkingKeyAsync(ct), HttpStatusCode.Forbidden, "Missing permission read:relay");
}
