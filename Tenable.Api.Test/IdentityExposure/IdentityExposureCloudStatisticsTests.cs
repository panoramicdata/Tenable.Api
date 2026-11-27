using System.Net;
using static Tenable.Api.Test.Support.IdentityExposureTestKit;
using static Tenable.Api.Test.Support.RecordedCallAssertions;

namespace Tenable.Api.Test.IdentityExposure;

public class IdentityExposureCloudStatisticsTests
{
	private const string StatisticsJson = """
		{"containerUuid": "c3d8423d-ff41-42f7-b3ce-4a4522d29a1c", "userUuid": "35e4f978-9059-46f9-bba9-00c47fdf2ca4", "siteId": "example-corp",
		"role": "ADMIN", "customerName": "Example Company", "isEnabled": true, "environmentType": "INTERNAL"}
		""";

	[Fact]
	public async Task Get_SendsGetAndReadsStatistics()
	{
		var call = await CaptureIeAsync((c, ct) => c.CloudStatistics.GetAsync(ct), StatisticsJson);
		call.ShouldBe(HttpMethod.Get, "/api/cloud-statistics");

		var statistics = await ReadMappedAsync((c, ct) => c.CloudStatistics.GetAsync(ct), StatisticsJson);
		statistics.Role.Should().Be("ADMIN");
	}

	[Fact]
	public Task Get_Forbidden_RaisesApiException()
		=> ShouldFailIeAsync((c, ct) => c.CloudStatistics.GetAsync(ct), HttpStatusCode.Forbidden, "License does not allow IoE");
}
