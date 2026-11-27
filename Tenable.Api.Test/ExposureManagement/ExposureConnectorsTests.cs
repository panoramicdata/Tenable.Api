using System.Net;
using Tenable.Api.ExposureManagement.Models;
using static Tenable.Api.Test.Support.RecordedCallAssertions;

namespace Tenable.Api.Test.ExposureManagement;

public class ExposureConnectorsTests
{
	[Fact]
	public async Task ListLogs_SendsFiltersAndReadsLogs()
	{
		var options = new ConnectorLogOptions { ConnectorId = 42, Status = ConnectorSyncStatus.Failed, StartDate = new DateOnly(2026, 11, 1), EndDate = new DateOnly(2026, 11, 8) };
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.ExposureManagement.Connectors.ListLogsAsync(options, ct), "{}");
		call.ShouldBe(HttpMethod.Get, "/api/v1/t1/connectors/logs", "?connector_id=42&status=FAILED&start_date=2026-11-01&end_date=2026-11-08");

		const string json = """
			{"total_count": 1, "items": [{"sync_uuid": "87e075ff-922b-49e4-b053-8562c3c3fe7f", "status": "SUCCEEDED", "type": "DELTA",
			"trigger_reason": "SCHEDULE", "connector_id": 42,
			"sync_timestamp": {"start": "2026-11-01T10:00:00Z", "end": "2026-11-01T10:02:00Z", "duration_ms": 120000},
			"sync_stages_info": [{"name": "FETCH", "status": "SUCCEEDED", "start_timestamp": "2026-11-01T10:00:00Z", "end_timestamp": "2026-11-01T10:01:00Z",
				"duration_ms": 60000, "external": true}],
			"sync_logs": [{"timestamp": "2026-11-01T10:00:01Z", "level": "INFO", "text": "Fetched 10 assets", "type": "REGULAR", "summarized_text": "10 assets"}]}]}
			""";
		var logs = await TestClient.ReadAsync<TenableCloudClient, ConnectorLogList>((c, ct) => c.ExposureManagement.Connectors.ListLogsAsync(null, ct), json);
		logs.Should().BeEquivalentTo(new ConnectorLogList
		{
			TotalCount = 1,
			Items =
			[
				new ConnectorSyncLog
				{
					SyncUuid = Guid.Parse("87e075ff-922b-49e4-b053-8562c3c3fe7f"),
					Status = ConnectorSyncStatus.Succeeded,
					Type = "DELTA",
					TriggerReason = "SCHEDULE",
					ConnectorId = 42,
					SyncTimestamp = new ConnectorSyncTimestamp { Start = At(10, 0, 0), End = At(10, 2, 0), DurationMs = 120000 },
					Stages = [new ConnectorSyncStage { Name = "FETCH", Status = "SUCCEEDED", StartTimestamp = At(10, 0, 0), EndTimestamp = At(10, 1, 0), DurationMs = 60000, External = true }],
					Logs = [new ConnectorSyncLogEntry { Timestamp = At(10, 0, 1), Level = "INFO", Text = "Fetched 10 assets", Type = "REGULAR", SummarizedText = "10 assets" }]
				}
			]
		});
	}

	[Fact]
	public async Task ListLogs_WithoutOptions_SendsNoQuery()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.ExposureManagement.Connectors.ListLogsAsync(null, ct), "{}");
		call.ShouldBe(HttpMethod.Get, "/api/v1/t1/connectors/logs");
	}

	[Fact]
	public Task Forbidden_RaisesApiException()
		=> TestClient.ShouldFailAsync<TenableCloudClient>(
			(c, ct) => c.ExposureManagement.Connectors.ListLogsAsync(null, ct),
			HttpStatusCode.Forbidden,
			"""{"message": "Insufficient privileges"}""",
			"Insufficient privileges");

	private static DateTimeOffset At(int hour, int minute, int second) => new(2026, 11, 1, hour, minute, second, TimeSpan.Zero);
}
