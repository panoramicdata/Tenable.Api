using Tenable.Api.Platform.Models.Exclusions;

namespace Tenable.Api.Test.Support;

/// <summary>A canned exclusion schedule shared by the scan and agent exclusion tests, and what it reads as and writes.</summary>
internal static class PlatformExclusionsTestKit
{
	/// <summary>A schedule as Tenable sends it.</summary>
	public const string ScheduleJson = """
		{"starttime": "2025-09-01 00:00:00", "endtime": "2025-09-02 00:00:00", "enabled": true,
		"rrules": {"freq": "WEEKLY", "interval": 2, "byweekday": "SU,MO", "bymonthday": 9}, "timezone": "America/Chicago"}
		""";

	/// <summary><see cref="Schedule"/> as the client writes it.</summary>
	public const string ScheduleBody = """{"enabled":true,"starttime":"2025-09-01 00:00:00","endtime":"2025-09-02 00:00:00","rrules":{"freq":"WEEKLY","interval":2,"byweekday":"SU,MO","bymonthday":9},"timezone":"America/Chicago"}""";

	/// <summary>What <see cref="ScheduleJson"/> reads as, and the schedule tests send.</summary>
	public static ExclusionSchedule Schedule() => new()
	{
		Enabled = true,
		StartTime = "2025-09-01 00:00:00",
		EndTime = "2025-09-02 00:00:00",
		Recurrence = new ExclusionRecurrence { Frequency = ExclusionFrequency.Weekly, Interval = 2, ByWeekday = "SU,MO", ByMonthDay = 9 },
		Timezone = "America/Chicago"
	};
}
