using System.Net;
using Tenable.Api.IdentityExposure.Models;
using static Tenable.Api.Test.Support.IdentityExposureTestKit;
using static Tenable.Api.Test.Support.RecordedCallAssertions;

namespace Tenable.Api.Test.IdentityExposure;

public class IdentityExposureReasonsTests
{
	private const string ReasonJson = """{"id": 4, "codename": "R-DONT-EXPIRE", "name": "Password never expires", "description": "The account is excluded from password renewal."}""";

	[Fact]
	public async Task ListByChecker_SendsPathAndReadsReasons()
	{
		var call = await CaptureIeAsync((c, ct) => c.Reasons.ListByCheckerAsync(1, 3, ct), "[]");
		call.ShouldBe(HttpMethod.Get, "/api/profiles/1/checkers/3/reasons");

		var reasons = await ReadMappedAsync((c, ct) => c.Reasons.ListByCheckerAsync(1, 3, ct), $"[{ReasonJson}]");
		reasons.Should().ContainSingle().Which.Should().BeEquivalentTo(new Reason { Id = 4, Codename = "R-DONT-EXPIRE", Name = "Password never expires", Description = "The account is excluded from password renewal." });
	}

	[Fact]
	public async Task ListByEvent_SendsPath()
	{
		var call = await CaptureIeAsync((c, ct) => c.Reasons.ListByEventAsync(1, 2, 3, 2176159, ct), "[]");
		call.ShouldBe(HttpMethod.Get, "/api/profiles/1/infrastructures/2/directories/3/events/2176159/reasons");
	}

	[Fact]
	public async Task List_SendsGet()
	{
		var call = await CaptureIeAsync((c, ct) => c.Reasons.ListAsync(ct), "[]");
		call.ShouldBe(HttpMethod.Get, "/api/reasons");
	}

	[Fact]
	public async Task Get_SendsIdAndReadsReason()
	{
		var call = await CaptureIeAsync((c, ct) => c.Reasons.GetAsync(4, ct), ReasonJson);
		call.ShouldBe(HttpMethod.Get, "/api/reasons/4");

		var reason = await ReadMappedAsync((c, ct) => c.Reasons.GetAsync(4, ct), ReasonJson);
		reason.Codename.Should().Be("R-DONT-EXPIRE");
	}

	[Fact]
	public Task Get_NotFound_RaisesApiException()
		=> ShouldFailIeAsync((c, ct) => c.Reasons.GetAsync(999, ct), HttpStatusCode.NotFound, "Reason not found");
}
