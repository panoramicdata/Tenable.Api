using System.Net;
using Tenable.Api.Enclave.Models;

namespace Tenable.Api.Test.Enclave;

public class EnclaveGlobalSettingsTests
{
	private const string Path = "/public/consec/api/v1/global-settings/asset-age-out";

	private const string SettingsJson = """
		{"enabled": true, "expire_assets_older_than_in_days": 30, "expires_assets_on_field": "last_scanned",
		 "created_at": "2026-10-01T08:00:00Z", "updated_at": "2026-11-01T09:30:00Z",
		 "schedule": {"start_at": "2026-11-02", "time": "02:30:00", "time_zone": "Europe/London", "frequency": "weekly", "repeat": 1, "repeat_on": [1, 4]}}
		""";

	[Fact]
	public async Task GetAssetAgeOut_ReadsSettings()
	{
		var call = await TestClient.CaptureAsync<TenableEnclaveClient>((c, ct) => c.GlobalSettings.GetAssetAgeOutAsync(ct), SettingsJson);
		call.ShouldBe(HttpMethod.Get, Path);

		var settings = await ReadWhenReadOnlyAsync<TenableEnclaveClient, AssetAgeOutSettings>((c, ct) => c.GlobalSettings.GetAssetAgeOutAsync(ct), SettingsJson);
		settings.Should().BeEquivalentTo(new AssetAgeOutSettings
		{
			Enabled = true,
			ExpireAssetsOlderThanInDays = 30,
			ExpiresAssetsOnField = "last_scanned",
			CreatedAt = new DateTimeOffset(2026, 10, 1, 8, 0, 0, TimeSpan.Zero),
			UpdatedAt = new DateTimeOffset(2026, 11, 1, 9, 30, 0, TimeSpan.Zero),
			Schedule = new Schedule { StartAt = "2026-11-02", Time = "02:30:00", TimeZone = "Europe/London", Frequency = ScheduleFrequency.Weekly, Repeat = 1, RepeatOn = [1, 4] }
		});
	}

	[Fact]
	public async Task UpdateAssetAgeOut_PatchesSettingsAndRun()
	{
		var request = new AssetAgeOutUpdateRequest
		{
			Enabled = true,
			ExpireAssetsOlderThanInDays = 60,
			Schedule = new Schedule { StartAt = "2026-12-01", Time = "01:00:00", TimeZone = "UTC", Frequency = ScheduleFrequency.Daily }
		};
		var call = await TestClient.CaptureAsync<TenableEnclaveClient>((c, ct) => c.GlobalSettings.UpdateAssetAgeOutAsync(request, true, ct), SettingsJson);
		call.ShouldBe(HttpMethod.Patch, Path, "?run=true", """{"enabled":true,"expire_assets_older_than_in_days":60,"schedule":{"start_at":"2026-12-01","time":"01:00:00","time_zone":"UTC","frequency":"daily"}}""");

		var withoutRun = await TestClient.CaptureAsync<TenableEnclaveClient>((c, ct) => c.GlobalSettings.UpdateAssetAgeOutAsync(new AssetAgeOutUpdateRequest { Enabled = false }, null, ct), SettingsJson);
		withoutRun.ShouldBe(HttpMethod.Patch, Path, body: """{"enabled":false}""");

		await ShouldBeRefusedWhenReadOnlyAsync<TenableEnclaveClient>((c, ct) => c.GlobalSettings.UpdateAssetAgeOutAsync(request, null, ct), "PATCH", Path);
	}

	[Fact]
	public Task Unauthorized_RaisesApiException()
		=> TestClient.ShouldFailAsync<TenableEnclaveClient>(
			(c, ct) => c.GlobalSettings.GetAssetAgeOutAsync(ct),
			HttpStatusCode.Unauthorized,
			"""{"message": "Invalid API key"}""",
			"Invalid API key");
}
