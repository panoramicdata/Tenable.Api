using System.Net;
using Tenable.Api.IdentityExposure.Models;
using static Tenable.Api.Test.Support.IdentityExposureTestKit;
using static Tenable.Api.Test.Support.RecordedCallAssertions;

namespace Tenable.Api.Test.IdentityExposure;

public class IdentityExposureDashboardsTests
{
	private const string DashboardJson = """{"id": 4, "name": "AD risk 360", "order": 1, "userId": 16}""";

	[Fact]
	public async Task List_SendsGetAndReadsDashboards()
	{
		var call = await CaptureIeAsync((c, ct) => c.Dashboards.ListAsync(ct), "[]");
		call.ShouldBe(HttpMethod.Get, "/api/dashboards");

		var dashboards = await ReadMappedAsync((c, ct) => c.Dashboards.ListAsync(ct), $"[{DashboardJson}]");
		dashboards.Should().ContainSingle().Which.Should().BeEquivalentTo(new Dashboard { Id = 4, Name = "AD risk 360", Order = 1, UserId = 16 });
	}

	[Fact]
	public async Task Create_PostsNameAndOrder()
	{
		var call = await CaptureIeAsync((c, ct) => c.Dashboards.CreateAsync(new DashboardCreateRequest { Name = "AD risk 360", Order = 1 }, ct), DashboardJson);
		call.ShouldBe(HttpMethod.Post, "/api/dashboards", body: """{"name":"AD risk 360","order":1}""");
	}

	[Fact]
	public async Task Get_SendsIdAndReadsDashboard()
	{
		var call = await CaptureIeAsync((c, ct) => c.Dashboards.GetAsync(4, ct), DashboardJson);
		call.ShouldBe(HttpMethod.Get, "/api/dashboards/4");

		var dashboard = await ReadMappedAsync((c, ct) => c.Dashboards.GetAsync(4, ct), DashboardJson);
		dashboard.UserId.Should().Be(16);
	}

	[Fact]
	public async Task Update_PatchesOnlyTheGivenFields()
	{
		var call = await CaptureIeAsync((c, ct) => c.Dashboards.UpdateAsync(4, new DashboardUpdateRequest { Order = 2 }, ct), DashboardJson);
		call.ShouldBe(HttpMethod.Patch, "/api/dashboards/4", body: """{"order":2}""");
	}

	[Fact]
	public async Task Delete_SendsDelete()
	{
		var call = await CaptureIeAsync((c, ct) => c.Dashboards.DeleteAsync(4, ct), "");
		call.ShouldBe(HttpMethod.Delete, "/api/dashboards/4");
	}

	[Fact]
	public async Task Writes_AreRefusedWhenReadOnly()
	{
		await ShouldRefuseIeAsync((c, ct) => c.Dashboards.CreateAsync(new DashboardCreateRequest { Name = "x", Order = 1 }, ct), "POST", "api/dashboards");
		await ShouldRefuseIeAsync((c, ct) => c.Dashboards.UpdateAsync(4, new DashboardUpdateRequest { Name = "x" }, ct), "PATCH", "api/dashboards/4");
		await ShouldRefuseIeAsync((c, ct) => c.Dashboards.DeleteAsync(4, ct), "DELETE", "api/dashboards/4");
	}

	[Fact]
	public Task Get_NotFound_RaisesApiException()
		=> ShouldFailIeAsync((c, ct) => c.Dashboards.GetAsync(99, ct), HttpStatusCode.NotFound, "Dashboard not found");
}
