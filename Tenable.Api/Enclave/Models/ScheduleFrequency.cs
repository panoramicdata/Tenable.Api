using System.Text.Json.Serialization;

namespace Tenable.Api.Enclave.Models;

/// <summary>How often an Enclave schedule repeats.</summary>
public enum ScheduleFrequency
{
	/// <summary>A value this library does not know.</summary>
	Unknown = 0,

	/// <summary>Once only.</summary>
	[JsonStringEnumMemberName("once")]
	Once,

	/// <summary>Every <see cref="Schedule.Repeat"/> days.</summary>
	[JsonStringEnumMemberName("daily")]
	Daily,

	/// <summary>Every <see cref="Schedule.Repeat"/> weeks, on the days in <see cref="Schedule.RepeatOn"/>.</summary>
	[JsonStringEnumMemberName("weekly")]
	Weekly,

	/// <summary>Every <see cref="Schedule.Repeat"/> months, on the days in <see cref="Schedule.RepeatOn"/>.</summary>
	[JsonStringEnumMemberName("monthly")]
	Monthly,

	/// <summary>Not scheduled.</summary>
	[JsonStringEnumMemberName("none")]
	None
}
