using System.Net;
using Tenable.Api.IdentityExposure.Models;
using static Tenable.Api.Test.Support.IdentityExposureTestKit;
using static Tenable.Api.Test.Support.RecordedCallAssertions;

namespace Tenable.Api.Test.IdentityExposure;

public class IdentityExposureAlertsTests
{
	private const string AlertJson = """{"id": 44593, "devianceId": 44590, "archived": false, "read": true, "date": "2026-10-25T05:05:28.662Z", "infrastructureId": 1, "directoryId": 3}""";

	[Fact]
	public async Task List_SendsFiltersAndPagingAndReadsAlerts()
	{
		var options = new AlertListOptions { Archived = true, Read = false, Page = 1, PerPage = 500 };
		var call = await CaptureIeAsync((c, ct) => c.Alerts.ListAsync(1, options, ct), "[]");
		call.ShouldBe(HttpMethod.Get, "/api/profiles/1/alerts", "?archived=true&read=false&page=1&perPage=500");

		var none = await CaptureIeAsync((c, ct) => c.Alerts.ListAsync(1, null, ct), "[]");
		none.Uri.Query.Should().BeEmpty();

		var alerts = await ReadMappedAsync((c, ct) => c.Alerts.ListAsync(1, null, ct), $"[{AlertJson}]");
		alerts.Should().ContainSingle().Which.Should().BeEquivalentTo(new Alert
		{
			Id = 44593,
			DevianceId = 44590,
			Archived = false,
			Read = true,
			Date = new DateTimeOffset(2026, 10, 25, 5, 5, 28, 662, TimeSpan.Zero),
			InfrastructureId = 1,
			DirectoryId = 3
		});
	}

	[Fact]
	public async Task UpdateAll_PatchesProfileAlerts()
	{
		var call = await CaptureIeAsync((c, ct) => c.Alerts.UpdateAllAsync(1, new AlertUpdateRequest { Read = true }, ct), "");
		call.ShouldBe(HttpMethod.Patch, "/api/profiles/1/alerts", body: """{"read":true}""");
	}

	[Fact]
	public async Task Get_SendsId()
	{
		var call = await CaptureIeAsync((c, ct) => c.Alerts.GetAsync(44593, ct), AlertJson);
		call.ShouldBe(HttpMethod.Get, "/api/alerts/44593");
	}

	[Fact]
	public async Task Update_PatchesAlertAndReadsIt()
	{
		var request = new AlertUpdateRequest { Archived = true, Read = true };
		var call = await CaptureIeAsync((c, ct) => c.Alerts.UpdateAsync(44593, request, ct), AlertJson);
		call.ShouldBe(HttpMethod.Patch, "/api/alerts/44593", body: """{"archived":true,"read":true}""");

		var alert = await ReadMappedAsync((c, ct) => c.Alerts.UpdateAsync(44593, request, ct), AlertJson);
		alert.Id.Should().Be(44593);
	}

	[Fact]
	public async Task Writes_AreRefusedWhenReadOnly()
	{
		await ShouldRefuseIeAsync((c, ct) => c.Alerts.UpdateAllAsync(1, new AlertUpdateRequest { Read = true }, ct), "PATCH", "api/profiles/1/alerts");
		await ShouldRefuseIeAsync((c, ct) => c.Alerts.UpdateAsync(2, new AlertUpdateRequest { Read = true }, ct), "PATCH", "api/alerts/2");
	}

	[Fact]
	public Task Get_NotFound_RaisesApiException()
		=> ShouldFailIeAsync((c, ct) => c.Alerts.GetAsync(1, ct), HttpStatusCode.NotFound, "Alert not found");
}
