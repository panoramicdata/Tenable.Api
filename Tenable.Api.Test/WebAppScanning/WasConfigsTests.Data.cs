using Tenable.Api.WebAppScanning.Models;
using static Tenable.Api.Test.WebAppScanning.WasSettingsTestData;
using static Tenable.Api.Test.WebAppScanning.WasTestData;

namespace Tenable.Api.Test.WebAppScanning;

internal static class WasConfigsTestsData
{
	internal const string ScheduleJson = """{"rrule":"FREQ=WEEKLY;INTERVAL=1;BYDAY=MO","starttime":"20261102T090000","timezone":"Europe/London","enabled":true,"launch":"WEEKLY"}""";

	internal const string PauseJson = """{"enabled":true,"timezone":"Europe/London","pause_window_schedule":{"sunday":{"start":"00:00","end":"23:59"},"monday":{"start":"09:00","end":"17:00"},"tuesday":{"start":"09:00","end":"17:00"},"wednesday":{"start":"09:00","end":"17:00"},"thursday":{"start":"09:00","end":"17:00"},"friday":{"start":"09:00","end":"17:00"},"saturday":{"start":"00:00","end":"23:59"}}}""";

	internal const string WindowsJson = """{"enabled":true,"time_zone":"Europe/London","windows":[{"type":"scan","start":{"day_of_week":"monday","time":"18:00"},"end":{"day_of_week":"tuesday","time":"06:00"}}]}""";

	internal const string PermissionJson = """{"entity":"user","entity_id":"77777777-8888-4999-8aaa-bbbbbbbbbbbb","level":"configure","permissions_id":"88888888-9999-4aaa-8bbb-cccccccccccc"}""";

	internal static readonly string CommonJson = $$$"""
		"description":"Weekly scan","tag_targets":["t1"],"applications":["a1"],"target":"https://www.example.com","user_template_id":"99999999-aaaa-4bbb-8ccc-dddddddddddd","schedule":{{{ScheduleJson}}},"pause_window":{{{PauseJson}}},"schedule_windows":{{{WindowsJson}}},"notifications":{"emails":["owner@example.com"]},"permissions":[{{{PermissionJson}}}],"results_visibility":"private","additional_properties":{"team":"web"},"settings":{{{SettingsJson}}}
		""";

	internal static readonly Guid OwnerId = Guid.Parse("aaaaaaaa-bbbb-4ccc-8ddd-eeeeeeeeeeee");

	internal static readonly Guid TemplateId = Guid.Parse("bbbbbbbb-cccc-4ddd-8eee-ffffffffffff");

	internal static WasSchedule Schedule() => new() { RRule = "FREQ=WEEKLY;INTERVAL=1;BYDAY=MO", StartTime = "20261102T090000", TimeZone = "Europe/London", Enabled = true, Launch = "WEEKLY" };

	internal static WasTimeRange Weekday() => new() { Start = "09:00", End = "17:00" };

	internal static WasTimeRange AllDay() => new() { Start = "00:00", End = "23:59" };

	internal static WasPermissionGrant Permission() => new()
	{
		Entity = "user",
		EntityId = Guid.Parse("77777777-8888-4999-8aaa-bbbbbbbbbbbb"),
		Level = "configure",
		PermissionsId = Guid.Parse("88888888-9999-4aaa-8bbb-cccccccccccc")
	};

	internal static WasScanConfigRequest FullRequest() => new()
	{
		Name = "Example",
		Targets = ["https://www.example.com"],
		OwnerId = OwnerId,
		TemplateId = TemplateId,
		FolderId = Guid.Parse("cccccccc-dddd-4eee-8fff-000000000000"),
		ScannerId = 12,
		DefaultPermissions = 16,
		Description = "Weekly scan",
		TagTargets = ["t1"],
		Applications = ["a1"],
		Target = "https://www.example.com",
		UserTemplateId = Guid.Parse("99999999-aaaa-4bbb-8ccc-dddddddddddd"),
		Schedule = Schedule(),
		PauseWindow = new WasPauseWindow
		{
			Enabled = true,
			TimeZone = "Europe/London",
			Schedule = new WasPauseWindowSchedule { Sunday = AllDay(), Monday = Weekday(), Tuesday = Weekday(), Wednesday = Weekday(), Thursday = Weekday(), Friday = Weekday(), Saturday = AllDay() }
		},
		ScheduleWindows = new WasScheduleWindows
		{
			Enabled = true,
			TimeZone = "Europe/London",
			Windows = [new WasScheduleWindow { Type = "scan", Start = new WasWindowBoundary { DayOfWeek = "monday", Time = "18:00" }, End = new WasWindowBoundary { DayOfWeek = "tuesday", Time = "06:00" } }]
		},
		Notifications = new WasNotifications { Emails = ["owner@example.com"] },
		Permissions = [Permission()],
		ResultsVisibility = "private",
		AdditionalProperties = Element("""{"team":"web"}"""),
		Settings = Settings()
	};

	internal static readonly string ConfigJson = $$$"""
		{"config_id": "8e1b7a5a-1d0b-4c39-9d6e-2b3f4a5c6d7e", "container_id": "container-1", "owner_id": "aaaaaaaa-bbbb-4ccc-8ddd-eeeeeeeeeeee",
		"template_id": "bbbbbbbb-cccc-4ddd-8eee-ffffffffffff", "name": "Example", "targets": ["https://www.example.com"], "scanner_id": 12,
		"folder": {"folder_id": "cccccccc-dddd-4eee-8fff-000000000000", "name": "Production"}, "in_trash": false, "default_permissions": "no_access",
		"in_remediation": true, "created_at": "2026-11-01T10:00:00Z", "updated_at": "2026-11-01T11:00:00Z", {{{CommonJson}}} }
		""";

	internal static WasScanConfig ExpectedConfig() => new()
	{
		ConfigId = ConfigId,
		ContainerId = "container-1",
		OwnerId = OwnerId,
		TemplateId = TemplateId,
		Name = "Example",
		Targets = ["https://www.example.com"],
		ScannerId = 12,
		Folder = new WasFolder { FolderId = Guid.Parse("cccccccc-dddd-4eee-8fff-000000000000"), Name = "Production" },
		InTrash = false,
		DefaultPermissions = "no_access",
		InRemediation = true,
		CreatedAt = At(10, 0),
		UpdatedAt = At(11, 0),
		Description = "Weekly scan",
		TagTargets = ["t1"],
		Applications = ["a1"],
		Target = "https://www.example.com",
		UserTemplateId = Guid.Parse("99999999-aaaa-4bbb-8ccc-dddddddddddd"),
		Schedule = Schedule(),
		PauseWindow = FullRequest().PauseWindow,
		ScheduleWindows = FullRequest().ScheduleWindows,
		Notifications = new WasNotifications { Emails = ["owner@example.com"] },
		Permissions = [Permission()],
		ResultsVisibility = "private"
	};

	internal static void ShouldMatchExpectedConfig(WasScanConfig config)
	{
		config.Should().BeEquivalentTo(ExpectedConfig(), o => WithoutJsonElements(o).Excluding(c => c.Settings));
		config.AdditionalProperties!.Value.GetRawText().Should().Be("""{"team":"web"}""");
		config.Settings.ShouldMatchSettingsTestData();
	}
}
