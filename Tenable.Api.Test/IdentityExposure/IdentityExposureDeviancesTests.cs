using System.Net;
using Tenable.Api.IdentityExposure.Models;
using static Tenable.Api.Test.Support.IdentityExposureTestKit;
using static Tenable.Api.Test.Support.RecordedCallAssertions;

namespace Tenable.Api.Test.IdentityExposure;

public partial class IdentityExposureDeviancesTests
{
	private const string DevianceJson = """
		{"id": 41133, "directoryId": 3, "checkerId": 3, "profileId": 1, "adObjectId": 90266, "reasonId": 4, "resolvedEventId": 2176170,
		"resolvedAt": "2026-10-02T10:00:00Z", "createdEventId": 2176163, "eventDate": "2024-12-09T15:28:38Z", "ignoreUntil": "2027-01-01T00:00:00Z",
		"devianceProviderId": "fe6aaaf1a25ddb3fc25ddcf67eddc5f4ed9fe42d", "attributes": [{"name": "Cn", "value": "elena.rossi"}],
		"description": {"template": "The <%= Cn %> user account never expires.", "replacements": [{"name": "Cn", "valueType": "string"}]}}
		""";

	private static readonly string[] NoValueType = ["$.attributes[].valueType"];

	private static readonly string[] NoValueTypeInList = ["$[].attributes[].valueType"];

	[Fact]
	public async Task ListChanged_SendsCursorAndReadsPage()
	{
		var page = $$$"""{"_embedded": {"deviance": [{{{DevianceJson}}}]}, "_links": {"next": "/api/deviances/changed?lastIdentifierSeen=41133"}}""";
		var call = await CaptureIeAsync((c, ct) => c.Deviances.ListChangedAsync(new ChangedDevianceOptions { LastIdentifierSeen = 41133, BatchSize = 100 }, ct), page);
		call.ShouldBe(HttpMethod.Get, "/api/deviances/changed", "?lastIdentifierSeen=41133&batchSize=100");

		var result = await ReadMappedAsync((c, ct) => c.Deviances.ListChangedAsync(null, ct), page, "$._embedded.deviance[].attributes[].valueType");
		result.Embedded!.Deviances.Should().ContainSingle().Which.Description!.Replacements.Should().ContainSingle();
		result.Links!.Next.Should().EndWith("lastIdentifierSeen=41133");
	}

	[Fact]
	public async Task Get_SendsDirectoryAndIdAndReadsDeviance()
	{
		var call = await CaptureIeAsync((c, ct) => c.Deviances.GetAsync(3, 41133, ct), DevianceJson);
		call.ShouldBe(HttpMethod.Get, "/api/directories/3/deviances/41133");

		var deviance = await ReadMappedAsync((c, ct) => c.Deviances.GetAsync(3, 41133, ct), DevianceJson, NoValueType);
		deviance.ResolvedEventId.Should().Be(2176170);
		deviance.Attributes.Should().ContainSingle().Which.ValueType.Should().BeNull();
	}

	[Fact]
	public async Task ExportByChecker_SendsLanguageAndReturnsCsv()
	{
		const string Csv = "\"Description\";\"Type\"\n\"Never expires\";\"LDAP\"\n";
		var call = await CaptureIeAsync((c, ct) => c.Deviances.ExportByCheckerAsync(1, 3, new DevianceExportOptions { Language = "en", Parameters = "x" }, ct), Csv);
		call.ShouldBe(HttpMethod.Get, "/api/export/profiles/1/checkers/3", "?language=en&parameters=x");

		using var content = await TestClient.ReadAsync<TenableIdentityExposureClient, HttpContent>((c, ct) => c.Deviances.ExportByCheckerAsync(1, 3, null, ct), Csv);
		(await content.ReadAsStringAsync(TestContext.Current.CancellationToken)).Should().Be(Csv);
	}

	[Fact]
	public async Task List_SendsPagingAndResolvedAndReadsDeviances()
	{
		var options = new DevianceListOptions { Page = 2, PerPage = 100, BatchSize = 50, LastIdentifierSeen = 41000, Resolved = DevianceResolution.Unresolved };
		var call = await CaptureIeAsync((c, ct) => c.Deviances.ListAsync(1, 3, options, ct), "[]");
		call.ShouldBe(HttpMethod.Get, "/api/infrastructures/1/directories/3/deviances", "?resolved=0&batchSize=50&lastIdentifierSeen=41000&page=2&perPage=100");

		var resolved = await CaptureIeAsync((c, ct) => c.Deviances.ListAsync(1, 3, new DevianceListOptions { Resolved = DevianceResolution.Resolved }, ct), "[]");
		resolved.Uri.Query.Should().Be("?resolved=1");

		var deviances = await ReadMappedAsync((c, ct) => c.Deviances.ListAsync(1, 3, null, ct), $"[{DevianceJson}]", NoValueTypeInList);
		deviances.Should().ContainSingle().Which.Id.Should().Be(41133);
	}

	[Fact]
	public async Task GetByInfrastructure_SendsPath()
	{
		var call = await CaptureIeAsync((c, ct) => c.Deviances.GetByInfrastructureAsync(1, 3, 41133, ct), DevianceJson);
		call.ShouldBe(HttpMethod.Get, "/api/infrastructures/1/directories/3/deviances/41133");
	}

	[Fact]
	public async Task Update_PatchesIgnoreUntilAndReadsDeviance()
	{
		var request = new DevianceUpdateRequest { IgnoreUntil = new DateTimeOffset(2027, 1, 1, 0, 0, 0, TimeSpan.Zero) };
		var call = await CaptureIeAsync((c, ct) => c.Deviances.UpdateAsync(1, 3, 41133, request, ct), DevianceJson);
		call.ShouldBe(HttpMethod.Patch, "/api/infrastructures/1/directories/3/deviances/41133", body: """{"ignoreUntil":"2027-01-01T00:00:00Z"}""");

		var stop = await CaptureIeAsync((c, ct) => c.Deviances.UpdateAsync(1, 3, 41133, new DevianceUpdateRequest { IgnoreUntil = null }, ct), DevianceJson);
		stop.Body.Should().Be("""{"ignoreUntil":null}""", "a null date stops ignoring the deviance");

		var deviance = await TestClient.ReadAsync<TenableIdentityExposureClient, Deviance>((c, ct) => c.Deviances.UpdateAsync(1, 3, 41133, request, ct), DevianceJson);
		deviance.IgnoreUntil.Should().Be(request.IgnoreUntil);
	}

	[Fact]
	public Task Get_NotFound_RaisesApiException()
		=> ShouldFailIeAsync((c, ct) => c.Deviances.GetAsync(3, 1, ct), HttpStatusCode.NotFound, "Deviance not found");
}
