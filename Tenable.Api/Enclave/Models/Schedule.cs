using System.Text.Json.Serialization;

namespace Tenable.Api.Enclave.Models;

/// <summary>
/// When an Enclave job (a registry scan, the asset age-out) runs. <see cref="StartAt"/>, <see cref="Time"/>,
/// <see cref="TimeZone"/> and <see cref="Frequency"/> are required when sending a schedule.
/// </summary>
public sealed class Schedule
{
	/// <summary>The first day the schedule applies (<c>start_at</c>), as Tenable writes it.</summary>
	[JsonPropertyName("start_at")]
	public string? StartAt { get; init; }

	/// <summary>The time of day to run (<c>time</c>), such as <c>02:30:00</c>.</summary>
	[JsonPropertyName("time")]
	public string? Time { get; init; }

	/// <summary>The IANA time zone of <see cref="Time"/> (<c>time_zone</c>), such as <c>Europe/London</c>.</summary>
	[JsonPropertyName("time_zone")]
	public string? TimeZone { get; init; }

	/// <summary>How often to run (<c>frequency</c>).</summary>
	[JsonPropertyName("frequency")]
	public ScheduleFrequency? Frequency { get; init; }

	/// <summary>The interval between runs, in units of <see cref="Frequency"/> (<c>repeat</c>).</summary>
	[JsonPropertyName("repeat")]
	public int? Repeat { get; init; }

	/// <summary>The days of the week or month to run on (<c>repeat_on</c>).</summary>
	[JsonPropertyName("repeat_on")]
	public IReadOnlyList<int>? RepeatOn { get; init; }
}
