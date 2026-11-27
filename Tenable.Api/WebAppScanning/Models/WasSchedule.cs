using System.Text.Json.Serialization;

namespace Tenable.Api.WebAppScanning.Models;

/// <summary>When scans of a configuration run.</summary>
public sealed class WasSchedule
{
	/// <summary>A recurrence rule per RFC 5545, such as <c>FREQ=WEEKLY;INTERVAL=1;BYDAY=MO</c> (<c>rrule</c>).</summary>
	[JsonPropertyName("rrule")]
	public string? RRule { get; init; }

	/// <summary>The start, as an RFC 5545 <c>dtstart</c> without its time zone, such as <c>20261101T090000</c> (<c>starttime</c>).</summary>
	[JsonPropertyName("starttime")]
	public string? StartTime { get; init; }

	/// <summary>The RFC 5545 time zone, such as <c>America/New_York</c> (<c>timezone</c>).</summary>
	[JsonPropertyName("timezone")]
	public string? TimeZone { get; init; }

	/// <summary>Whether the schedule is enabled (<c>enabled</c>).</summary>
	[JsonPropertyName("enabled")]
	public bool? Enabled { get; init; }

	/// <summary>How often the schedule repeats: <c>DAILY</c>, <c>WEEKLY</c>, <c>MONTHLY</c> or <c>ONETIME</c> (<c>launch</c>).</summary>
	[JsonPropertyName("launch")]
	public string? Launch { get; init; }
}
