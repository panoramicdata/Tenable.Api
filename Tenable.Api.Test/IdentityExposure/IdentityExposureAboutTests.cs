using System.Net;
using Tenable.Api.IdentityExposure.Models;
using static Tenable.Api.Test.Support.IdentityExposureTestKit;
using static Tenable.Api.Test.Support.RecordedCallAssertions;

namespace Tenable.Api.Test.IdentityExposure;

public class IdentityExposureAboutTests
{
	private const string AboutJson = """{"hostname": "customer.tenable.ad", "version": "v3.126.0", "isSaaSDeployment": true}""";

	[Fact]
	public async Task Get_SendsGetAndReadsInstance()
	{
		var call = await CaptureIeAsync((c, ct) => c.About.GetAsync(ct), AboutJson);
		call.ShouldBe(HttpMethod.Get, "/api/about");

		var about = await ReadMappedAsync((c, ct) => c.About.GetAsync(ct), AboutJson);
		about.Should().BeEquivalentTo(new AboutInfo { Hostname = "customer.tenable.ad", Version = "v3.126.0", IsSaasDeployment = true });
	}

	[Fact]
	public Task Get_Unauthorized_RaisesApiException()
		=> ShouldFailIeAsync((c, ct) => c.About.GetAsync(ct), HttpStatusCode.Unauthorized, "Invalid API key");
}
