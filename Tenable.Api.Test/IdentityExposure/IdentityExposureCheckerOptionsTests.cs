using System.Net;
using Tenable.Api.IdentityExposure.Models;
using static Tenable.Api.Test.Support.IdentityExposureTestKit;
using static Tenable.Api.Test.Support.RecordedCallAssertions;

namespace Tenable.Api.Test.IdentityExposure;

public class IdentityExposureCheckerOptionsTests
{
	private const string OptionJson = """
		{"id": 59, "codename": "O-CRITICITY", "profileId": 1, "directoryId": 3, "value": "50", "valueType": "integer",
		"name": "Severity level", "description": "Indicates the importance of this indicator.", "translations": ["en", "fr"],
		"staged": false, "checkerId": 3}
		""";

	[Fact]
	public async Task List_SendsStageAndReadsOptions()
	{
		var call = await CaptureIeAsync((c, ct) => c.CheckerOptions.ListAsync(1, 3, OptionStage.Applied, ct), "[]");
		call.ShouldBe(HttpMethod.Get, "/api/profiles/1/checkers/3/checker-options", "?staged=0");

		var options = await ReadMappedAsync((c, ct) => c.CheckerOptions.ListAsync(1, 3, null, ct), $"[{OptionJson}]");
		options.Should().ContainSingle().Which.CheckerId.Should().Be(3);
	}

	[Fact]
	public async Task Create_PostsOptionsAndIsRefusedWhenReadOnly()
	{
		var requests = IdentityExposureAttackTypeOptionsTests.OptionRequests();
		var call = await CaptureIeAsync((c, ct) => c.CheckerOptions.CreateAsync(1, 3, requests, ct), $"[{OptionJson}]");
		call.ShouldBe(HttpMethod.Post, "/api/profiles/1/checkers/3/checker-options", body: IdentityExposureAttackTypeOptionsTests.OptionRequestBody);

		await ShouldRefuseIeAsync((c, ct) => c.CheckerOptions.CreateAsync(1, 3, requests, ct), "POST", "api/profiles/1/checkers/3/checker-options");
	}

	[Fact]
	public Task List_NotFound_RaisesApiException()
		=> ShouldFailIeAsync((c, ct) => c.CheckerOptions.ListAsync(1, 999, null, ct), HttpStatusCode.NotFound, "Checker not found");
}
