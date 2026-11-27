using Tenable.Api.IdentityExposure.Models;
using static Tenable.Api.Test.Support.IdentityExposureTestKit;
using static Tenable.Api.Test.Support.RecordedCallAssertions;

namespace Tenable.Api.Test.IdentityExposure;

public partial class IdentityExposureDeviancesTests
{
	private static readonly DeviancesIgnoreRequest StopIgnoring = new() { IgnoreUntil = null };

	[Fact]
	public async Task SearchByAdObject_PostsDatesWithPagingAndIsAllowedWhenReadOnly()
	{
		var request = new DevianceAdObjectSearchRequest { DateStart = new DateTimeOffset(2026, 10, 1, 0, 0, 0, TimeSpan.Zero), ShowIgnored = true };
		var call = await CaptureIeAsync((c, ct) => c.Deviances.SearchByAdObjectAsync(1, 3, 90266, request, new PageOptions { PerPage = 10 }, ct), "[]");
		call.ShouldBe(HttpMethod.Post, "/api/profiles/1/checkers/3/ad-objects/90266/deviances", "?perPage=10", """{"dateStart":"2026-10-01T00:00:00Z","showIgnored":true}""");

		var unset = await CaptureIeAsync((c, ct) => c.Deviances.SearchByAdObjectAsync(1, 3, 90266, new DevianceAdObjectSearchRequest { ShowIgnored = null }, null, ct), "[]");
		unset.Body.Should().Be("""{"showIgnored":null}""", "showIgnored is required, even when null");

		var found = await ReadWhenReadOnlyIeAsync((c, ct) => c.Deviances.SearchByAdObjectAsync(1, 3, 90266, request, null, ct), $"[{DevianceJson}]");
		found.Should().ContainSingle();
	}

	[Fact]
	public async Task IgnoreByAdObject_PatchesNullAndSendsRange()
	{
		var range = new DevianceRangeOptions { ReasonIds = [4, 5], DateStart = new DateTimeOffset(2026, 10, 1, 0, 0, 0, TimeSpan.Zero), DateEnd = new DateTimeOffset(2026, 11, 1, 0, 0, 0, TimeSpan.Zero) };
		var call = await CaptureIeAsync((c, ct) => c.Deviances.IgnoreByAdObjectAsync(1, 3, 90266, StopIgnoring, range, ct), "");
		call.ShouldBe(
			HttpMethod.Patch,
			"/api/profiles/1/checkers/3/ad-objects/90266/deviances",
			"?reasonIds=4&reasonIds=5&dateStart=2026-10-01T00%3A00%3A00Z&dateEnd=2026-11-01T00%3A00%3A00Z",
			"""{"ignoreUntil":null}""");

		await ShouldRefuseIeAsync((c, ct) => c.Deviances.IgnoreByAdObjectAsync(1, 3, 90266, StopIgnoring, null, ct), "PATCH", "api/profiles/1/checkers/3/ad-objects/90266/deviances");
	}

	[Fact]
	public async Task SearchByChecker_PostsExpressionWithCursorAndIsAllowedWhenReadOnly()
	{
		var request = new DevianceCheckerSearchRequest { Expression = new SearchExpression { And = [new Dictionary<string, string> { ["Cn"] = "admin" }] } };
		var options = new DeviancePageOptions { Page = 1, PerPage = 20, BatchSize = 5, LastIdentifierSeen = 9 };
		var call = await CaptureIeAsync((c, ct) => c.Deviances.SearchByCheckerAsync(1, 3, request, options, ct), "[]");
		call.ShouldBe(HttpMethod.Post, "/api/profiles/1/checkers/3/deviances", "?batchSize=5&lastIdentifierSeen=9&page=1&perPage=20", """{"expression":{"AND":[{"Cn":"admin"}]}}""");

		var empty = await CaptureIeAsync((c, ct) => c.Deviances.SearchByCheckerAsync(1, 3, new DevianceCheckerSearchRequest { Expression = new SearchExpression() }, null, ct), "[]");
		empty.Body.Should().Be("""{"expression":{}}""", "an empty expression applies no filter");

		var found = await ReadWhenReadOnlyIeAsync((c, ct) => c.Deviances.SearchByCheckerAsync(1, 3, request, null, ct), $"[{DevianceJson}]");
		found.Should().ContainSingle();
	}

	[Fact]
	public async Task IgnoreByChecker_PatchesDateWithoutRepeatingThePath()
	{
		var request = new DeviancesIgnoreRequest { IgnoreUntil = new DateTimeOffset(2027, 1, 1, 0, 0, 0, TimeSpan.Zero) };
		var call = await CaptureIeAsync((c, ct) => c.Deviances.IgnoreByCheckerAsync(1, 3, request, ct), "");
		call.ShouldBe(HttpMethod.Patch, "/api/profiles/1/checkers/3/deviances", body: """{"ignoreUntil":"2027-01-01T00:00:00Z"}""");

		await ShouldRefuseIeAsync((c, ct) => c.Deviances.IgnoreByCheckerAsync(1, 3, StopIgnoring, ct), "PATCH", "api/profiles/1/checkers/3/deviances");
	}

	[Fact]
	public async Task ListByChecker_SendsPaging()
	{
		var call = await CaptureIeAsync((c, ct) => c.Deviances.ListByCheckerAsync(1, 2, 3, 4, new PageOptions { Page = 3 }, ct), "[]");
		call.ShouldBe(HttpMethod.Get, "/api/profiles/1/infrastructures/2/directories/3/checkers/4/deviances", "?page=3");
	}

	[Fact]
	public async Task SearchByEvent_PostsCheckersAndReasonsAndIsAllowedWhenReadOnly()
	{
		var request = new DevianceEventSearchRequest { Checkers = [13], Reasons = [27, 28] };
		var call = await CaptureIeAsync((c, ct) => c.Deviances.SearchByEventAsync(1, 2, 3, 2176159, request, new PageOptions { Page = 1 }, ct), "[]");
		call.ShouldBe(HttpMethod.Post, "/api/profiles/1/infrastructures/2/directories/3/events/2176159/deviances", "?page=1", """{"checkers":[13],"reasons":[27,28]}""");

		var found = await ReadWhenReadOnlyIeAsync((c, ct) => c.Deviances.SearchByEventAsync(1, 2, 3, 2176159, request, null, ct), $"[{DevianceJson}]");
		found.Should().ContainSingle();
	}

	[Fact]
	public Task Update_IsRefusedWhenReadOnly()
		=> ShouldRefuseIeAsync((c, ct) => c.Deviances.UpdateAsync(1, 3, 41133, new DevianceUpdateRequest(), ct), "PATCH", "api/infrastructures/1/directories/3/deviances/41133");
}
