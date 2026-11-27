using System.Text.Json.Serialization;

namespace Tenable.Api.Enclave.Models;

/// <summary>A Container Security registry scan as a search returns it, with its last run.</summary>
public sealed class RegistryScanSummary
{
	/// <summary>The scan ID (<c>id</c>).</summary>
	[JsonPropertyName("id")]
	public string? Id { get; init; }

	/// <summary>The scan name (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The scanner ID (<c>scanner_id</c>).</summary>
	[JsonPropertyName("scanner_id")]
	public string? ScannerId { get; init; }

	/// <summary>The scanner name (<c>scanner_name</c>).</summary>
	[JsonPropertyName("scanner_name")]
	public string? ScannerName { get; init; }

	/// <summary>The registry type (<c>registry_type</c>).</summary>
	[JsonPropertyName("registry_type")]
	public string? RegistryType { get; init; }

	/// <summary>The registry type as displayed (<c>registry_type_description</c>).</summary>
	[JsonPropertyName("registry_type_description")]
	public string? RegistryTypeDescription { get; init; }

	/// <summary>The registry URL (<c>registry_url</c>).</summary>
	[JsonPropertyName("registry_url")]
	public string? RegistryUrl { get; init; }

	/// <summary>When the scan was created (<c>created_at</c>).</summary>
	[JsonPropertyName("created_at")]
	public DateTimeOffset? CreatedAt { get; init; }

	/// <summary>When the scan was last changed (<c>updated_at</c>).</summary>
	[JsonPropertyName("updated_at")]
	public DateTimeOffset? UpdatedAt { get; init; }

	/// <summary>When the scan last started (<c>last_started</c>).</summary>
	[JsonPropertyName("last_started")]
	public DateTimeOffset? LastStarted { get; init; }

	/// <summary>When the scan last finished (<c>last_completed</c>).</summary>
	[JsonPropertyName("last_completed")]
	public DateTimeOffset? LastCompleted { get; init; }

	/// <summary>
	/// The scan status (<c>scan_status</c>): <c>pending</c>, <c>running_collection</c>, <c>done_collection</c>,
	/// <c>running_assessment</c>, <c>done</c>, <c>cancelled</c>, <c>cancellation_successful</c> or <c>error</c>.
	/// </summary>
	[JsonPropertyName("scan_status")]
	public string? ScanStatus { get; init; }

	/// <summary>The scan status as displayed (<c>scan_status_description</c>), such as <c>In Progress</c>.</summary>
	[JsonPropertyName("scan_status_description")]
	public string? ScanStatusDescription { get; init; }

	/// <summary>The schedule's first day (<c>schedule_start_at</c>).</summary>
	[JsonPropertyName("schedule_start_at")]
	public string? ScheduleStartAt { get; init; }

	/// <summary>The schedule's time of day (<c>schedule_time</c>).</summary>
	[JsonPropertyName("schedule_time")]
	public string? ScheduleTime { get; init; }

	/// <summary>The schedule's time zone (<c>schedule_time_zone</c>).</summary>
	[JsonPropertyName("schedule_time_zone")]
	public string? ScheduleTimeZone { get; init; }

	/// <summary>How often the scan runs (<c>schedule_frequency</c>).</summary>
	[JsonPropertyName("schedule_frequency")]
	public ScheduleFrequency? ScheduleFrequency { get; init; }

	/// <summary>The interval between runs (<c>schedule_repeat</c>).</summary>
	[JsonPropertyName("schedule_repeat")]
	public int? ScheduleRepeat { get; init; }

	/// <summary>The days of the week or month the scan runs on (<c>schedule_repeat_on</c>).</summary>
	[JsonPropertyName("schedule_repeat_on")]
	public IReadOnlyList<int> ScheduleRepeatOn { get; init; } = [];

	/// <summary>When the scan runs next (<c>next_execution_time</c>).</summary>
	[JsonPropertyName("next_execution_time")]
	public DateTimeOffset? NextExecutionTime { get; init; }

	/// <summary>Whether the scan is deleted (<c>deleted</c>).</summary>
	[JsonPropertyName("deleted")]
	public bool? Deleted { get; init; }
}
