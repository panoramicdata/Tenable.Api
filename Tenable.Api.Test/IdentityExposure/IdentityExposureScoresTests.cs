using System.Net;
using Tenable.Api.IdentityExposure.Models;
using static Tenable.Api.Test.Support.IdentityExposureTestKit;
using static Tenable.Api.Test.Support.RecordedCallAssertions;

namespace Tenable.Api.Test.IdentityExposure;

public class IdentityExposureScoresTests
{
	[Fact]
	public async Task List_SendsRepeatedFiltersAndReadsScores()
	{
		const string Json = """[{"directoryId": 3, "score": 72.5}]""";
		var options = new ScoreOptions { DirectoryIds = [1, 3], CheckerIds = [7], ReasonIds = [4, 5] };
		var call = await CaptureIeAsync((c, ct) => c.Scores.ListAsync(1, options, ct), Json);
		call.ShouldBe(HttpMethod.Get, "/api/profiles/1/scores", "?directoryIds=1&directoryIds=3&checkerIds=7&reasonIds=4&reasonIds=5");

		var none = await CaptureIeAsync((c, ct) => c.Scores.ListAsync(1, null, ct), "[]");
		none.Uri.Query.Should().BeEmpty();

		var scores = await ReadMappedAsync((c, ct) => c.Scores.ListAsync(1, null, ct), Json);
		scores.Should().ContainSingle().Which.Should().BeEquivalentTo(new Score { DirectoryId = 3, Value = 72.5 });
	}

	[Fact]
	public Task List_Forbidden_RaisesApiException()
		=> ShouldFailIeAsync((c, ct) => c.Scores.ListAsync(1, null, ct), HttpStatusCode.Forbidden, "Missing permission read:score");
}
