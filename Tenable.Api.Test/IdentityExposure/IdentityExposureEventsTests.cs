using System.Net;
using Tenable.Api.IdentityExposure.Models;
using static Tenable.Api.Test.Support.IdentityExposureTestKit;
using static Tenable.Api.Test.Support.RecordedCallAssertions;

namespace Tenable.Api.Test.IdentityExposure;

public class IdentityExposureEventsTests
{
	private const string EventJson = """{"id": 2301505, "adObjectId": 90266, "directoryId": 3, "type": "LDAP", "date": "2026-10-06T15:17:35Z"}""";

	[Fact]
	public async Task Get_SendsDirectoryAndIdAndReadsEvent()
	{
		var call = await CaptureIeAsync((c, ct) => c.Events.GetAsync(3, 2301505, ct), EventJson);
		call.ShouldBe(HttpMethod.Get, "/api/directories/3/events/2301505");

		var adEvent = await ReadMappedAsync((c, ct) => c.Events.GetAsync(3, 2301505, ct), EventJson);
		adEvent.Should().BeEquivalentTo(new AdEvent { Id = 2301505, AdObjectId = 90266, DirectoryId = 3, Type = "LDAP", Date = new DateTimeOffset(2026, 10, 6, 15, 17, 35, TimeSpan.Zero) });
	}

	[Fact]
	public async Task Search_PostsFiltersAndIsAllowedWhenReadOnly()
	{
		var request = new EventSearchRequest
		{
			Expression = new SearchExpression { Or = [new Dictionary<string, string> { ["cn"] = "admin" }] },
			Order = new EventSearchOrder { Column = "id", Direction = SortDirection.Ascending },
			ProfileId = 1,
			DirectoryIds = [3],
			DateStart = new DateTimeOffset(2026, 10, 1, 0, 0, 0, TimeSpan.Zero),
			DateEnd = new DateTimeOffset(2026, 10, 2, 0, 0, 0, TimeSpan.Zero)
		};
		var call = await CaptureIeAsync((c, ct) => c.Events.SearchAsync(request, ct), "[]");
		call.ShouldBe(
			HttpMethod.Post,
			"/api/events/search",
			body: """{"expression":{"OR":[{"cn":"admin"}]},"order":{"column":"id","direction":"asc"},"profileId":1,"directoryIds":[3],"dateStart":"2026-10-01T00:00:00Z","dateEnd":"2026-10-02T00:00:00Z"}""");

		var events = await ReadWhenReadOnlyIeAsync((c, ct) => c.Events.SearchAsync(request, ct), $"[{EventJson}]");
		events.Should().ContainSingle().Which.Id.Should().Be(2301505);
	}

	[Fact]
	public async Task GetByInfrastructure_SendsPath()
	{
		var call = await CaptureIeAsync((c, ct) => c.Events.GetByInfrastructureAsync(1, 3, 2301505, ct), EventJson);
		call.ShouldBe(HttpMethod.Get, "/api/infrastructures/1/directories/3/events/2301505");
	}

	[Fact]
	public Task Get_NotFound_RaisesApiException()
		=> ShouldFailIeAsync((c, ct) => c.Events.GetAsync(3, 1, ct), HttpStatusCode.NotFound, "Event not found");
}
