using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Exclusions;

/// <summary>
/// When an exclusion applies. The start and end are wall-clock times in <see cref="Timezone"/>, so they are kept as the
/// text Tenable uses, <c>YYYY-MM-DD HH:MM:SS</c>.
/// </summary>
public sealed class ExclusionSchedule
{
	/// <summary>
	/// <see langword="true"/> for a scheduled exclusion; <see langword="false"/> for one that always applies (<c>enabled</c>).
	/// </summary>
	[JsonPropertyName("enabled")]
	public bool? Enabled { get; init; }

	/// <summary>The start, as <c>YYYY-MM-DD HH:MM:SS</c> in <see cref="Timezone"/> (<c>starttime</c>).</summary>
	[JsonPropertyName("starttime")]
	public string? StartTime { get; init; }

	/// <summary>The end, as <c>YYYY-MM-DD HH:MM:SS</c> in <see cref="Timezone"/> (<c>endtime</c>).</summary>
	[JsonPropertyName("endtime")]
	public string? EndTime { get; init; }

	/// <summary>The recurrence rules (<c>rrules</c>).</summary>
	[JsonPropertyName("rrules")]
	public ExclusionRecurrence? Recurrence { get; init; }

	/// <summary>The time zone (<c>timezone</c>), such as <c>America/Chicago</c>.</summary>
	[JsonPropertyName("timezone")]
	public string? Timezone { get; init; }
}
