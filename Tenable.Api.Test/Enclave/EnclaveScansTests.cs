using System.Net;
using Tenable.Api.Enclave.Models;
using static Tenable.Api.Test.Support.EnclaveContainerSecurityTestKit;

namespace Tenable.Api.Test.Enclave;

public class EnclaveScansTests
{
	private const string ScanId = "7b8c9d0e-0000-4000-8000-000000000004";
	private const string ScannerId = "0d1e2f3a-0000-4000-8000-000000000003";

	private const string RequestJson = $$$"""{"scanner_id":"{{{ScannerId}}}","name":"Harbor nightly","registry_url":"https://registry.example.com","registry_type":"HARBOR","user_name":"robot","password":"fake-password","schedule":{"start_at":"2026-12-01","time":"01:00:00","time_zone":"UTC","frequency":"monthly","repeat":1,"repeat_on":[1,15]}}""";

	[Fact]
	public async Task Search_PostsQueryAndReadsScans()
	{
		const string Row = $$"""
			{"id": "{{ScanId}}", "name": "Harbor nightly", "scanner_id": "{{ScannerId}}", "scanner_name": "Registry scanner",
			 "registry_type": "HARBOR", "registry_type_description": "Harbor", "registry_url": "https://registry.example.com",
			 "created_at": "2026-11-01T00:00:00Z", "updated_at": "2026-11-02T00:00:00Z", "last_started": "2026-11-03T01:00:00Z",
			 "last_completed": "2026-11-03T01:30:00Z", "scan_status": "done", "scan_status_description": "Completed",
			 "schedule_start_at": "2026-11-01", "schedule_time": "01:00:00", "schedule_time_zone": "UTC", "schedule_frequency": "daily",
			 "schedule_repeat": 1, "schedule_repeat_on": [], "next_execution_time": "2026-11-04T01:00:00Z", "deleted": false}
			""";
		var call = await TestClient.CaptureAsync<TenableEnclaveClient>((c, ct) => c.Scans.SearchAsync(Search(), ct), Page(Row));
		call.ShouldBe(HttpMethod.Post, Prefix + "scans/search", body: SearchJson);

		var page = await ReadWhenReadOnlyAsync<TenableEnclaveClient, SearchPage<RegistryScanSummary>>((c, ct) => c.Scans.SearchAsync(new SearchRequest(), ct), Page(Row));
		page.ShouldHaveEnclavePagination();
		page.Items.Should().ContainSingle().Which.Should().BeEquivalentTo(new RegistryScanSummary
		{
			Id = ScanId,
			Name = "Harbor nightly",
			ScannerId = ScannerId,
			ScannerName = "Registry scanner",
			RegistryType = "HARBOR",
			RegistryTypeDescription = "Harbor",
			RegistryUrl = "https://registry.example.com",
			CreatedAt = new DateTimeOffset(2026, 11, 1, 0, 0, 0, TimeSpan.Zero),
			UpdatedAt = new DateTimeOffset(2026, 11, 2, 0, 0, 0, TimeSpan.Zero),
			LastStarted = new DateTimeOffset(2026, 11, 3, 1, 0, 0, TimeSpan.Zero),
			LastCompleted = new DateTimeOffset(2026, 11, 3, 1, 30, 0, TimeSpan.Zero),
			ScanStatus = "done",
			ScanStatusDescription = "Completed",
			ScheduleStartAt = "2026-11-01",
			ScheduleTime = "01:00:00",
			ScheduleTimeZone = "UTC",
			ScheduleFrequency = ScheduleFrequency.Daily,
			ScheduleRepeat = 1,
			ScheduleRepeatOn = [],
			NextExecutionTime = new DateTimeOffset(2026, 11, 4, 1, 0, 0, TimeSpan.Zero),
			Deleted = false
		});
	}

	[Fact]
	public async Task Get_ReadsScan()
	{
		const string Response = $$"""
			{"id": "{{ScanId}}", "scanner_id": "{{ScannerId}}", "name": "Harbor nightly", "registry_url": "https://registry.example.com",
			 "registry_type": "HARBOR", "user_name": "robot",
			 "schedule": {"start_at": "2026-11-01", "time": "01:00:00", "time_zone": "UTC", "frequency": "once", "repeat": 0, "repeat_on": null} }
			""";
		var call = await TestClient.CaptureAsync<TenableEnclaveClient>((c, ct) => c.Scans.GetAsync(ScanId, ct), Response);
		call.ShouldBe(HttpMethod.Get, Prefix + "scans/" + ScanId);

		var scan = await TestClient.ReadAsync<TenableEnclaveClient, RegistryScan>((c, ct) => c.Scans.GetAsync(ScanId, ct), Response);
		scan.Should().BeEquivalentTo(new RegistryScan
		{
			Id = ScanId,
			ScannerId = ScannerId,
			Name = "Harbor nightly",
			RegistryUrl = "https://registry.example.com",
			RegistryType = "HARBOR",
			UserName = "robot",
			Schedule = new Schedule { StartAt = "2026-11-01", Time = "01:00:00", TimeZone = "UTC", Frequency = ScheduleFrequency.Once, Repeat = 0, RepeatOn = null }
		});
	}

	[Fact]
	public async Task Create_PostsScanAndRun()
	{
		var call = await TestClient.CaptureAsync<TenableEnclaveClient>((c, ct) => c.Scans.CreateAsync(Request(), true, ct), "{}");
		call.ShouldBe(HttpMethod.Post, Prefix + "scans", "?run=true", RequestJson);

		var withoutRun = await TestClient.CaptureAsync<TenableEnclaveClient>((c, ct) => c.Scans.CreateAsync(Request(), null, ct), "{}");
		withoutRun.Uri.Query.Should().BeEmpty();
	}

	[Fact]
	public async Task Update_PutsScan()
	{
		var request = new RegistryScanRequest { Id = Guid.Parse(ScanId), ScannerId = Guid.Parse(ScannerId), Name = "n", RegistryUrl = "u", RegistryType = "HARBOR" };
		var call = await TestClient.CaptureAsync<TenableEnclaveClient>((c, ct) => c.Scans.UpdateAsync(ScanId, request, false, ct), "{}");
		call.ShouldBe(HttpMethod.Put, Prefix + "scans/" + ScanId, "?run=false", $$$"""{"id":"{{{ScanId}}}","scanner_id":"{{{ScannerId}}}","name":"n","registry_url":"u","registry_type":"HARBOR"}""");
	}

	[Fact]
	public async Task Delete_DeletesScan()
	{
		var call = await TestClient.CaptureAsync<TenableEnclaveClient>((c, ct) => c.Scans.DeleteAsync(ScanId, ct), "{}");
		call.ShouldBe(HttpMethod.Delete, Prefix + "scans/" + ScanId);
	}

	[Fact]
	public async Task RunAndStop_PutToScan()
	{
		var run = await TestClient.CaptureAsync<TenableEnclaveClient>((c, ct) => c.Scans.RunAsync(ScanId, ct), "{}");
		run.ShouldBe(HttpMethod.Put, Prefix + "scans/" + ScanId + "/run");

		var stop = await TestClient.CaptureAsync<TenableEnclaveClient>((c, ct) => c.Scans.StopAsync(ScanId, ct), "{}");
		stop.ShouldBe(HttpMethod.Put, Prefix + "scans/" + ScanId + "/stop");
	}

	[Fact]
	public async Task Writes_AreRefusedWhenReadOnly()
	{
		await ShouldBeRefusedWhenReadOnlyAsync<TenableEnclaveClient>((c, ct) => c.Scans.CreateAsync(Request(), null, ct), "POST", Prefix + "scans");
		await ShouldBeRefusedWhenReadOnlyAsync<TenableEnclaveClient>((c, ct) => c.Scans.UpdateAsync(ScanId, Request(), null, ct), "PUT", Prefix + "scans/" + ScanId);
		await ShouldBeRefusedWhenReadOnlyAsync<TenableEnclaveClient>((c, ct) => c.Scans.DeleteAsync(ScanId, ct), "DELETE", Prefix + "scans/" + ScanId);
		await ShouldBeRefusedWhenReadOnlyAsync<TenableEnclaveClient>((c, ct) => c.Scans.RunAsync(ScanId, ct), "PUT", Prefix + "scans/" + ScanId + "/run");
		await ShouldBeRefusedWhenReadOnlyAsync<TenableEnclaveClient>((c, ct) => c.Scans.StopAsync(ScanId, ct), "PUT", Prefix + "scans/" + ScanId + "/stop");
	}

	[Fact]
	public Task Conflict_RaisesApiException()
		=> TestClient.ShouldFailAsync<TenableEnclaveClient>(
			(c, ct) => c.Scans.RunAsync(ScanId, ct),
			HttpStatusCode.Conflict,
			"""{"message": "Scan is already running"}""",
			"Scan is already running");

	private static RegistryScanRequest Request() => new()
	{
		ScannerId = Guid.Parse(ScannerId),
		Name = "Harbor nightly",
		RegistryUrl = "https://registry.example.com",
		RegistryType = "HARBOR",
		UserName = "robot",
		Password = "fake-password",
		Schedule = new Schedule { StartAt = "2026-12-01", Time = "01:00:00", TimeZone = "UTC", Frequency = ScheduleFrequency.Monthly, Repeat = 1, RepeatOn = [1, 15] }
	};
}
