using System.Text.Json;
using System.Text.Json.Serialization;

namespace Tenable.Api.WebAppScanning.Models;

/// <summary>The properties a scan configuration has both when it is written and when it is read.</summary>
/// <remarks>
/// Lists here are <see langword="null"/> when absent rather than empty, so a request leaves out what it does not set.
/// </remarks>
public abstract class WasScanConfigFields
{
	/// <summary>A summary of the configuration's purpose (<c>description</c>).</summary>
	[JsonPropertyName("description")]
	public string? Description { get; init; }

	/// <summary>The UUIDs of tags whose assets are scanned (<c>tag_targets</c>).</summary>
	[JsonPropertyName("tag_targets")]
	public IReadOnlyList<string>? TagTargets { get; init; }

	/// <summary>The UUIDs of web application assets to scan (<c>applications</c>).</summary>
	[JsonPropertyName("applications")]
	public IReadOnlyList<string>? Applications { get; init; }

	/// <summary>The URL of the application to scan; deprecated in favour of the targets (<c>target</c>).</summary>
	[JsonPropertyName("target")]
	public string? Target { get; init; }

	/// <summary>The UUID of the user-defined template the configuration derives from (<c>user_template_id</c>).</summary>
	[JsonPropertyName("user_template_id")]
	public Guid? UserTemplateId { get; init; }

	/// <summary>When scans run; not scheduled by default (<c>schedule</c>).</summary>
	[JsonPropertyName("schedule")]
	public WasSchedule? Schedule { get; init; }

	/// <summary>When scheduled scans must not run (<c>pause_window</c>).</summary>
	[JsonPropertyName("pause_window")]
	public WasPauseWindow? PauseWindow { get; init; }

	/// <summary>When scheduled scans may run or must pause (<c>schedule_windows</c>).</summary>
	[JsonPropertyName("schedule_windows")]
	public WasScheduleWindows? ScheduleWindows { get; init; }

	/// <summary>Who is emailed when a scan completes (<c>notifications</c>).</summary>
	[JsonPropertyName("notifications")]
	public WasNotifications? Notifications { get; init; }

	/// <summary>The permissions of users and groups (<c>permissions</c>).</summary>
	[JsonPropertyName("permissions")]
	public IReadOnlyList<WasPermissionGrant>? Permissions { get; init; }

	/// <summary>Where results show: <c>public</c> or <c>private</c> when written, <c>dashboard</c> or <c>private</c> when read (<c>results_visibility</c>).</summary>
	[JsonPropertyName("results_visibility")]
	public string? ResultsVisibility { get; init; }

	/// <summary>Additional configuration properties as key-value pairs (<c>additional_properties</c>).</summary>
	[JsonPropertyName("additional_properties")]
	public JsonElement? AdditionalProperties { get; init; }

	/// <summary>The scan settings (<c>settings</c>).</summary>
	[JsonPropertyName("settings")]
	public WasScanSettings? Settings { get; init; }
}
