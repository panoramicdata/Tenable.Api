using System.Net;
using static Tenable.Api.Test.Support.IdentityExposureTestKit;
using static Tenable.Api.Test.Support.RecordedCallAssertions;

namespace Tenable.Api.Test.IdentityExposure;

public class IdentityExposureMetricsTests
{
	[Fact]
	public async Task Get_SendsGetAndReturnsText()
	{
		const string Metrics = "process_cpu_seconds_total 12.5";
		var call = await CaptureIeAsync((c, ct) => c.Metrics.GetAsync(ct), Metrics);
		call.ShouldBe(HttpMethod.Get, "/api/metrics");

		var text = await TestClient.ReadAsync<TenableIdentityExposureClient, string>((c, ct) => c.Metrics.GetAsync(ct), Metrics);
		text.Should().Be(Metrics);
	}

	[Fact]
	public Task Get_Unauthorized_RaisesApiException()
		=> ShouldFailIeAsync((c, ct) => c.Metrics.GetAsync(ct), HttpStatusCode.Unauthorized, "Invalid API key");
}
