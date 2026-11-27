using System.Text.Json.Serialization;

namespace Tenable.Api.WebAppScanning.Models;

/// <summary>When scheduled scans may run or must pause.</summary>
public sealed class WasScheduleWindows
{
	/// <summary>Whether the windows are enabled (<c>enabled</c>).</summary>
	[JsonPropertyName("enabled")]
	public bool? Enabled { get; init; }

	/// <summary>The time zone of the windows (<c>time_zone</c>).</summary>
	[JsonPropertyName("time_zone")]
	public string? TimeZone { get; init; }

	/// <summary>The windows (<c>windows</c>).</summary>
	[JsonPropertyName("windows")]
	public IReadOnlyList<WasScheduleWindow>? Windows { get; init; }
}
