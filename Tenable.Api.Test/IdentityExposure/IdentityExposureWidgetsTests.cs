using System.Net;
using System.Text.Json;
using Tenable.Api.IdentityExposure.Models;
using static Tenable.Api.Test.Support.IdentityExposureTestKit;
using static Tenable.Api.Test.Support.RecordedCallAssertions;

namespace Tenable.Api.Test.IdentityExposure;

public class IdentityExposureWidgetsTests
{
	private const string WidgetJson = """{"id": 9, "posX": 0, "posY": 1, "width": 4, "height": 2, "dashboardId": 4, "title": "Users"}""";

	private const string OptionsJson = """{"type": "BigNumber", "series": [{"dataOptions": {"type": "User", "duration": 3600, "directoryIds": [1], "active": true}, "displayOptions": {"label": "Active users"}}]}""";

	[Fact]
	public async Task List_SendsGetAndReadsWidgets()
	{
		var call = await CaptureIeAsync((c, ct) => c.Widgets.ListAsync(4, ct), "[]");
		call.ShouldBe(HttpMethod.Get, "/api/dashboards/4/widgets");

		var widgets = await ReadMappedAsync((c, ct) => c.Widgets.ListAsync(4, ct), $"[{WidgetJson}]");
		widgets.Should().ContainSingle().Which.Should().BeEquivalentTo(new Widget { Id = 9, PosX = 0, PosY = 1, Width = 4, Height = 2, DashboardId = 4, Title = "Users" });
	}

	[Fact]
	public async Task Create_PostsPositionSizeAndTitle()
	{
		var request = new WidgetCreateRequest { PosX = 0, PosY = 1, Width = 4, Height = 2, Title = "Users" };
		var call = await CaptureIeAsync((c, ct) => c.Widgets.CreateAsync(4, request, ct), WidgetJson);
		call.ShouldBe(HttpMethod.Post, "/api/dashboards/4/widgets", body: """{"posX":0,"posY":1,"width":4,"height":2,"title":"Users"}""");
	}

	[Fact]
	public async Task Get_SendsIdsAndReadsWidget()
	{
		var call = await CaptureIeAsync((c, ct) => c.Widgets.GetAsync(4, 9, ct), WidgetJson);
		call.ShouldBe(HttpMethod.Get, "/api/dashboards/4/widgets/9");

		var widget = await ReadMappedAsync((c, ct) => c.Widgets.GetAsync(4, 9, ct), WidgetJson);
		widget.DashboardId.Should().Be(4);
	}

	[Fact]
	public async Task Update_PatchesOnlyTheGivenFields()
	{
		var request = new WidgetUpdateRequest { Id = 9, PosX = 2, PosY = 0, Width = 6, Height = 3, Title = "All users" };
		var call = await CaptureIeAsync((c, ct) => c.Widgets.UpdateAsync(4, 9, request, ct), WidgetJson);
		call.ShouldBe(HttpMethod.Patch, "/api/dashboards/4/widgets/9", body: """{"id":9,"posX":2,"posY":0,"width":6,"height":3,"title":"All users"}""");
	}

	[Fact]
	public async Task Delete_SendsDelete()
	{
		var call = await CaptureIeAsync((c, ct) => c.Widgets.DeleteAsync(4, 9, ct), "");
		call.ShouldBe(HttpMethod.Delete, "/api/dashboards/4/widgets/9");
	}

	[Fact]
	public async Task GetOptions_SendsGetAndReadsSeries()
	{
		var call = await CaptureIeAsync((c, ct) => c.Widgets.GetOptionsAsync(4, 9, ct), OptionsJson);
		call.ShouldBe(HttpMethod.Get, "/api/dashboards/4/widgets/9/options");

		var options = await ReadMappedAsync((c, ct) => c.Widgets.GetOptionsAsync(4, 9, ct), OptionsJson);
		var series = options.Series.Should().ContainSingle().Subject;
		series.DataOptions!.Value.GetProperty("duration").GetInt32().Should().Be(3600);
		series.DisplayOptions!.Label.Should().Be("Active users");
	}

	[Fact]
	public async Task SetOptions_PutsSeries()
	{
		var call = await CaptureIeAsync((c, ct) => c.Widgets.SetOptionsAsync(4, 9, Options(), ct), "");
		call.ShouldBe(HttpMethod.Put, "/api/dashboards/4/widgets/9/options", body: """{"type":"BigNumber","series":[{"dataOptions":{"type":"User","duration":3600},"displayOptions":{"label":"Users"}}]}""");
	}

	[Fact]
	public async Task Writes_AreRefusedWhenReadOnly()
	{
		await ShouldRefuseIeAsync((c, ct) => c.Widgets.CreateAsync(4, new WidgetCreateRequest { PosX = 0, PosY = 0, Width = 1, Height = 1, Title = "x" }, ct), "POST", "api/dashboards/4/widgets");
		await ShouldRefuseIeAsync((c, ct) => c.Widgets.UpdateAsync(4, 9, new WidgetUpdateRequest(), ct), "PATCH", "api/dashboards/4/widgets/9");
		await ShouldRefuseIeAsync((c, ct) => c.Widgets.DeleteAsync(4, 9, ct), "DELETE", "api/dashboards/4/widgets/9");
		await ShouldRefuseIeAsync((c, ct) => c.Widgets.SetOptionsAsync(4, 9, Options(), ct), "PUT", "api/dashboards/4/widgets/9/options");
	}

	[Fact]
	public Task Get_NotFound_RaisesApiException()
		=> ShouldFailIeAsync((c, ct) => c.Widgets.GetAsync(4, 99, ct), HttpStatusCode.NotFound, "Widget not found");

	private static WidgetOptions Options() => new()
	{
		Type = "BigNumber",
		Series = [new WidgetSeries { DataOptions = JsonSerializer.SerializeToElement(new { type = "User", duration = 3600 }), DisplayOptions = new WidgetDisplayOptions { Label = "Users" } }]
	};
}
