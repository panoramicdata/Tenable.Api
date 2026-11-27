using System.Net;
using static Tenable.Api.Test.Support.IdentityExposureTestKit;
using static Tenable.Api.Test.Support.RecordedCallAssertions;

namespace Tenable.Api.Test.IdentityExposure;

public class IdentityExposureCheckersTests
{
	private const string CheckerJson = """
		{"id": 2, "codename": "C-GPOLICY-DISABLED-UNLINKED", "categoryId": 3, "remediationCost": 20, "name": "Unlinked GPO",
		"description": "Unused GPOs slow the directory.", "execSummary": "Too many unlinked GPOs.",
		"vulnerabilityDetail": {"detail": "They increase replication.", "exploitability": "No exploit is required"},
		"attackerKnownTools": [{"name": "Tool", "url": "https://example.com/tool", "author": "Someone"}],
		"resources": [{"name": "Docs", "url": "https://example.com/docs", "type": "hyperlink"}],
		"recommendation": {"name": "Clean up", "description": "Remove unused GPOs.", "execSummary": "Remove them.", "detail": "Delete or link them.",
		"resources": [{"name": "Guide", "url": "https://example.com/guide", "type": "hyperlink"}]}}
		""";

	[Fact]
	public async Task List_SendsGetAndReadsCheckers()
	{
		var call = await CaptureIeAsync((c, ct) => c.Checkers.ListAsync(ct), "[]");
		call.ShouldBe(HttpMethod.Get, "/api/checkers");

		var checkers = await ReadMappedAsync((c, ct) => c.Checkers.ListAsync(ct), $"[{CheckerJson}]");
		checkers.Should().ContainSingle().Which.Recommendation!.Resources.Should().ContainSingle();
	}

	[Fact]
	public async Task Get_SendsIdAndReadsChecker()
	{
		var call = await CaptureIeAsync((c, ct) => c.Checkers.GetAsync(2, ct), CheckerJson);
		call.ShouldBe(HttpMethod.Get, "/api/checkers/2");

		var checker = await ReadMappedAsync((c, ct) => c.Checkers.GetAsync(2, ct), CheckerJson);
		checker.VulnerabilityDetail!.Exploitability.Should().Be("No exploit is required");
	}

	[Fact]
	public Task Get_NotFound_RaisesApiException()
		=> ShouldFailIeAsync((c, ct) => c.Checkers.GetAsync(999, ct), HttpStatusCode.NotFound, "Checker not found");
}
