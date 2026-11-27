using System.Text.Json.Serialization;

namespace Tenable.Api.WebAppScanning.Models;

/// <summary>When scheduled scans must not run.</summary>
public sealed class WasPauseWindow
{
	/// <summary>Whether the pause window is enabled (<c>enabled</c>).</summary>
	[JsonPropertyName("enabled")]
	public bool? Enabled { get; init; }

	/// <summary>The RFC 5545 time zone (<c>timezone</c>).</summary>
	[JsonPropertyName("timezone")]
	public string? TimeZone { get; init; }

	/// <summary>The pause times of each day (<c>pause_window_schedule</c>).</summary>
	[JsonPropertyName("pause_window_schedule")]
	public WasPauseWindowSchedule? Schedule { get; init; }
}
