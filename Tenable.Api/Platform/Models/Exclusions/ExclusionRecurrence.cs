using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Exclusions;

/// <summary>The recurrence rules of an exclusion schedule (<c>rrules</c>).</summary>
public sealed class ExclusionRecurrence
{
	/// <summary>How often the schedule repeats (<c>freq</c>); required when writing.</summary>
	[JsonPropertyName("freq")]
	public ExclusionFrequency? Frequency { get; init; }

	/// <summary>The interval (<c>interval</c>), such as 2 for every second day.</summary>
	[JsonPropertyName("interval")]
	public int? Interval { get; init; }

	/// <summary>The days a weekly rule repeats on, comma-separated (<c>byweekday</c>): <c>SU</c>, <c>MO</c>, <c>TU</c>, <c>WE</c>, <c>TH</c>, <c>FR</c>, <c>SA</c>.</summary>
	[JsonPropertyName("byweekday")]
	public string? ByWeekday { get; init; }

	/// <summary>The day of the month a monthly rule repeats on (<c>bymonthday</c>).</summary>
	[JsonPropertyName("bymonthday")]
	public int? ByMonthDay { get; init; }
}
