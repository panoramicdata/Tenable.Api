using Tenable.Api.Asm.Models;

namespace Tenable.Api.Test.Asm;

public class AsmAlertsTests
{
	private const string Response = """[{"id": 3, "smart_folder_id": 11, "new_assets": 4, "date": "2026-11-20T00:00:00Z"}]""";

	[Fact]
	public async Task List_SendsOptionsAndReadsAlerts()
	{
		var options = new AlertListOptions { Offset = 50, Limit = 25, Date = new DateOnly(2026, 11, 20) };
		var call = await TestClient.CaptureAsync<TenableAsmClient>((c, ct) => c.Alerts.ListAsync(options, ct), Response);
		call.ShouldBe(HttpMethod.Get, "/api/1.0/alerts", "?offset=50&limit=25&date=2026-11-20");

		var alerts = await TestClient.ReadAsync<TenableAsmClient, IReadOnlyList<Alert>>((c, ct) => c.Alerts.ListAsync(null, ct), Response);
		alerts.Should().ContainSingle().Which.Should().BeEquivalentTo(new Alert { Id = 3, SmartFolderId = 11, NewAssets = 4, Date = new DateTimeOffset(2026, 11, 20, 0, 0, 0, TimeSpan.Zero) });
	}

	[Fact]
	public async Task List_WithoutOptions_SendsNoQuery()
	{
		var call = await TestClient.CaptureAsync<TenableAsmClient>((c, ct) => c.Alerts.ListAsync(null, ct), "[]");
		call.ShouldBe(HttpMethod.Get, "/api/1.0/alerts");
	}
}
