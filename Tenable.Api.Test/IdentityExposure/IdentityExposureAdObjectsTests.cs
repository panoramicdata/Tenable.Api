using System.Net;
using Tenable.Api.IdentityExposure.Models;
using static Tenable.Api.Test.Support.IdentityExposureTestKit;
using static Tenable.Api.Test.Support.RecordedCallAssertions;

namespace Tenable.Api.Test.IdentityExposure;

public class IdentityExposureAdObjectsTests
{
	internal const string AdObjectJson = """{"id": 90266, "directoryId": 3, "objectId": "3:cf9ddbb4-d15f-4b0a-983b-3d9a722286f9", "type": "LDAP", "objectAttributes": [{"name": "primarygroupid", "value": "513", "valueType": "integer"}]}""";

	private const string DeviantJson = """{"id": 90266, "directoryId": 3, "objectId": "3:cf9ddbb4", "type": "LDAP", "objectAttributes": [{"name": "cn", "value": "\"jordan.lee\"", "valueType": "string"}], "reasons": [4, 3000]}""";

	private const string SearchBody = """{"expression":{"OR":[{"cn":"jordan"}]},"directories":[1,3],"reasons":[4],"dateStart":"2026-10-01T00:00:00Z","dateEnd":"2026-10-31T00:00:00Z","showIgnored":null}""";

	[Fact]
	public async Task List_SendsGetAndReadsPage()
	{
		var page = $$$"""{"_embedded": {"ad-objects": [{{{AdObjectJson}}}]}, "_links": {"next": "/api/ad-objects?lastIdentifierSeen=90266"}}""";
		var call = await CaptureIeAsync((c, ct) => c.AdObjects.ListAsync(ct), page);
		call.ShouldBe(HttpMethod.Get, "/api/ad-objects");

		var result = await ReadMappedAsync((c, ct) => c.AdObjects.ListAsync(ct), page);
		result.Embedded!.AdObjects.Should().ContainSingle().Which.ObjectAttributes[0].Value.Should().Be("513");
		result.Links!.Next.Should().Be("/api/ad-objects?lastIdentifierSeen=90266");
	}

	[Fact]
	public async Task Get_SendsDirectoryAndIdAndReadsObject()
	{
		var call = await CaptureIeAsync((c, ct) => c.AdObjects.GetAsync(3, 90266, ct), AdObjectJson);
		call.ShouldBe(HttpMethod.Get, "/api/directories/3/ad-objects/90266");

		var adObject = await ReadMappedAsync((c, ct) => c.AdObjects.GetAsync(3, 90266, ct), AdObjectJson);
		adObject.Should().BeEquivalentTo(new AdObject
		{
			Id = 90266,
			DirectoryId = 3,
			ObjectId = "3:cf9ddbb4-d15f-4b0a-983b-3d9a722286f9",
			Type = "LDAP",
			ObjectAttributes = [new AttributeValue { Name = "primarygroupid", Value = "513", ValueType = "integer" }]
		});
	}

	[Fact]
	public async Task GetByInfrastructure_SendsPath()
	{
		var call = await CaptureIeAsync((c, ct) => c.AdObjects.GetByInfrastructureAsync(1, 3, 90266, ct), AdObjectJson);
		call.ShouldBe(HttpMethod.Get, "/api/infrastructures/1/directories/3/ad-objects/90266");
	}

	[Fact]
	public async Task GetAtEvent_SendsPath()
	{
		var call = await CaptureIeAsync((c, ct) => c.AdObjects.GetAtEventAsync(1, 3, 2301505, 90266, ct), AdObjectJson);
		call.ShouldBe(HttpMethod.Get, "/api/infrastructures/1/directories/3/events/2301505/ad-objects/90266");
	}

	[Fact]
	public async Task ListChanges_SendsRepeatedAttributeNamesAndReadsChanges()
	{
		const string Changes = """[{"attributeName": "usnchanged", "valueType": "integer", "values": {"before": "1476991", "after": "1496351", "current": "1496351"}}]""";
		var call = await CaptureIeAsync((c, ct) => c.AdObjects.ListChangesAsync(1, 3, 2301505, 90266, ["usnchanged", "cn"], ct), Changes);
		call.ShouldBe(HttpMethod.Get, "/api/infrastructures/1/directories/3/events/2301505/ad-objects/90266/changes", "?wantedValues=usnchanged&wantedValues=cn");

		var all = await CaptureIeAsync((c, ct) => c.AdObjects.ListChangesAsync(1, 3, 2301505, 90266, null, ct), "[]");
		all.Uri.Query.Should().BeEmpty();

		var changes = await ReadMappedAsync((c, ct) => c.AdObjects.ListChangesAsync(1, 3, 2301505, 90266, null, ct), Changes);
		changes.Should().ContainSingle().Which.Values!.Before.Should().Be("1476991");
	}

	[Fact]
	public async Task GetByChecker_SendsShowIgnoredAndReadsReasons()
	{
		var call = await CaptureIeAsync((c, ct) => c.AdObjects.GetByCheckerAsync(1, 3, 90266, true, ct), DeviantJson);
		call.ShouldBe(HttpMethod.Get, "/api/profiles/1/checkers/3/ad-objects/90266", "?showIgnored=true");

		var deviant = await ReadMappedAsync((c, ct) => c.AdObjects.GetByCheckerAsync(1, 3, 90266, null, ct), DeviantJson);
		deviant.Reasons.Should().Equal(4, 3000);
	}

	[Fact]
	public async Task SearchByChecker_PostsFiltersWithPagingAndIsAllowedWhenReadOnly()
	{
		var call = await CaptureIeAsync((c, ct) => c.AdObjects.SearchByCheckerAsync(1, 3, SearchRequest(), new PageOptions { Page = 2, PerPage = 50 }, ct), "[]");
		call.ShouldBe(HttpMethod.Post, "/api/profiles/1/checkers/3/ad-objects/search", "?page=2&perPage=50", SearchBody);

		var found = await ReadWhenReadOnlyIeAsync((c, ct) => c.AdObjects.SearchByCheckerAsync(1, 3, SearchRequest(), null, ct), $"[{DeviantJson}]");
		found.Should().ContainSingle().Which.Reasons.Should().Equal(4, 3000);

		var mapped = await ReadMappedAsync((c, ct) => c.AdObjects.SearchByCheckerAsync(1, 3, SearchRequest(), null, ct), $"[{DeviantJson}]");
		mapped[0].ObjectAttributes.Should().ContainSingle();
	}

	[Fact]
	public Task Get_NotFound_RaisesApiException()
		=> ShouldFailIeAsync((c, ct) => c.AdObjects.GetAsync(3, 1, ct), HttpStatusCode.NotFound, "AD object not found");

	private static AdObjectSearchRequest SearchRequest() => new()
	{
		Expression = new SearchExpression { Or = [new Dictionary<string, string> { ["cn"] = "jordan" }] },
		Directories = [1, 3],
		Reasons = [4],
		DateStart = new DateTimeOffset(2026, 10, 1, 0, 0, 0, TimeSpan.Zero),
		DateEnd = new DateTimeOffset(2026, 10, 31, 0, 0, 0, TimeSpan.Zero),
		ShowIgnored = null
	};
}
