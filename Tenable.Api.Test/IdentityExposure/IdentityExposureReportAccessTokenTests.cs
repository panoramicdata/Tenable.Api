using System.Net;
using Tenable.Api.IdentityExposure.Models;
using static Tenable.Api.Test.Support.IdentityExposureTestKit;
using static Tenable.Api.Test.Support.RecordedCallAssertions;

namespace Tenable.Api.Test.IdentityExposure;

public class IdentityExposureReportAccessTokenTests
{
	private const string TokenJson = """{"reportAccessToken": "fake-report-token"}""";

	[Fact]
	public async Task Get_SendsGetAndReadsToken()
	{
		var call = await CaptureIeAsync((c, ct) => c.ReportAccessToken.GetAsync(ct), TokenJson);
		call.ShouldBe(HttpMethod.Get, "/api/report-access-token");

		var token = await ReadMappedAsync((c, ct) => c.ReportAccessToken.GetAsync(ct), TokenJson);
		token.Token.Should().Be("fake-report-token");
	}

	[Fact]
	public async Task Refresh_PostsAndReadsTheNewTokenOrNothing()
	{
		var call = await CaptureIeAsync((c, ct) => c.ReportAccessToken.RefreshAsync(ct), TokenJson);
		call.ShouldBe(HttpMethod.Post, "/api/report-access-token/refresh");

		var token = await TestClient.ReadAsync<TenableIdentityExposureClient, ReportAccessToken?>((c, ct) => c.ReportAccessToken.RefreshAsync(ct), TokenJson);
		token!.Token.Should().Be("fake-report-token");

		var stub = TestClient.Stub("", HttpStatusCode.NoContent);
		using var client = TestClient.Create<TenableIdentityExposureClient>(stub);
		(await client.ReportAccessToken.RefreshAsync(TestContext.Current.CancellationToken)).Should().BeNull("a 204 carries no body");
	}

	[Fact]
	public Task Refresh_IsRefusedWhenReadOnly()
		=> ShouldRefuseIeAsync((c, ct) => c.ReportAccessToken.RefreshAsync(ct), "POST", "api/report-access-token/refresh");

	[Fact]
	public Task Get_Forbidden_RaisesApiException()
		=> ShouldFailIeAsync((c, ct) => c.ReportAccessToken.GetAsync(ct), HttpStatusCode.Forbidden, "Missing permission read:report");
}
