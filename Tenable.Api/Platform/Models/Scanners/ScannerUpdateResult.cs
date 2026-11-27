using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Scanners;

/// <summary>
/// A scanner as <c>PUT scanners/{scanner_id}</c> returns it, with its capacity and capabilities.
/// </summary>
/// <remarks>
/// Tenable sends <see cref="Created"/>, <see cref="Modified"/> and <see cref="LastConnect"/> in Unix milliseconds here (in
/// seconds elsewhere), so they are kept as numbers; <see cref="CreatedInSeconds"/> and <see cref="ModifiedInSeconds"/> are
/// the same moments as dates.
/// </remarks>
public sealed class ScannerUpdateResult : ScannerBase
{
	/// <summary>When the scanner was linked (<c>created</c>), in Unix milliseconds.</summary>
	[JsonPropertyName("created")]
	public long? Created { get; init; }

	/// <summary>When the scanner was last changed (<c>modified</c>), in Unix milliseconds.</summary>
	[JsonPropertyName("modified")]
	public long? Modified { get; init; }

	/// <summary>When the scanner last connected (<c>last_connect</c>), in Unix milliseconds.</summary>
	[JsonPropertyName("last_connect")]
	public long? LastConnect { get; init; }

	/// <summary>When the scanner was linked (<c>created_in_seconds</c>).</summary>
	[JsonPropertyName("created_in_seconds")]
	public DateTimeOffset? CreatedInSeconds { get; init; }

	/// <summary>When the scanner was last changed (<c>modified_in_seconds</c>).</summary>
	[JsonPropertyName("modified_in_seconds")]
	public DateTimeOffset? ModifiedInSeconds { get; init; }

	/// <summary>The container the scanner is linked to (<c>container_uuid</c>).</summary>
	[JsonPropertyName("container_uuid")]
	public string? ContainerUuid { get; init; }

	/// <summary>The UUID of the scanner's network (<c>network_id</c>).</summary>
	[JsonPropertyName("network_id")]
	public string? NetworkId { get; init; }

	/// <summary>The default permissions on the scanner (<c>default_permissions</c>): 16, 24, 32, 40 or 64.</summary>
	[JsonPropertyName("default_permissions")]
	public int? DefaultPermissions { get; init; }

	/// <summary>Whether the scanner is distributed (<c>distributed</c>).</summary>
	[JsonPropertyName("distributed")]
	public bool? Distributed { get; init; }

	/// <summary>The most scan tasks the scanner runs at once (<c>max_tasks</c>).</summary>
	[JsonPropertyName("max_tasks")]
	public int? MaxTasks { get; init; }

	/// <summary>The most targets the scanner scans at once (<c>max_targets</c>).</summary>
	[JsonPropertyName("max_targets")]
	public int? MaxTargets { get; init; }

	/// <summary>The most targets in one scan task (<c>task_max_targets</c>).</summary>
	[JsonPropertyName("task_max_targets")]
	public int? TaskMaxTargets { get; init; }

	/// <summary>Whether settings changes are waiting to reach the scanner (<c>settings_pending</c>).</summary>
	[JsonPropertyName("settings_pending")]
	public bool? SettingsPending { get; init; }

	/// <summary>Whether the scanner is waiting to restart (<c>restart_pending</c>).</summary>
	[JsonPropertyName("restart_pending")]
	public bool? RestartPending { get; init; }

	/// <summary>Whether it is a system scanner (<c>system</c>).</summary>
	[JsonPropertyName("system")]
	public bool? System { get; init; }

	/// <summary>Whether it is a Nessus scanner (<c>scanner_scanner</c>).</summary>
	[JsonPropertyName("scanner_scanner")]
	public bool? ScannerScanner { get; init; }

	/// <summary>Whether it is a system group scanner (<c>system_group_scanner</c>).</summary>
	[JsonPropertyName("system_group_scanner")]
	public bool? SystemGroupScanner { get; init; }

	/// <summary>Whether it is a system Nessus scanner (<c>system_scanner_scanner</c>).</summary>
	[JsonPropertyName("system_scanner_scanner")]
	public bool? SystemScannerScanner { get; init; }

	/// <summary>Whether it is a system web application scanner (<c>system_webapp_scanner</c>).</summary>
	[JsonPropertyName("system_webapp_scanner")]
	public bool? SystemWebappScanner { get; init; }

	/// <summary>Whether it is a Nessus Network Monitor (<c>pvs</c>).</summary>
	[JsonPropertyName("pvs")]
	public bool? Pvs { get; init; }

	/// <summary>Whether the scanner receives Nessus plugin updates (<c>given_nessus_updates</c>).</summary>
	[JsonPropertyName("given_nessus_updates")]
	public bool? GivenNessusUpdates { get; init; }

	/// <summary>Whether it is an Industrial Security scanner (<c>industrial_security</c>).</summary>
	[JsonPropertyName("industrial_security")]
	public bool? IndustrialSecurity { get; init; }

	/// <summary>Whether it is a web application scanner (<c>webapp</c>).</summary>
	[JsonPropertyName("webapp")]
	public bool? Webapp { get; init; }

	/// <summary>Whether it is a Log Correlation Engine (<c>lce</c>).</summary>
	[JsonPropertyName("lce")]
	public bool? Lce { get; init; }

	/// <summary>Whether it is an AWS scanner (<c>aws</c>).</summary>
	[JsonPropertyName("aws")]
	public bool? Aws { get; init; }

	/// <summary>Whether it is a cloud scanner group (<c>cloud_group</c>).</summary>
	[JsonPropertyName("cloud_group")]
	public bool? CloudGroup { get; init; }

	/// <summary>Whether it is an Active Directory scanner (<c>active_directory</c>).</summary>
	[JsonPropertyName("active_directory")]
	public bool? ActiveDirectory { get; init; }

	/// <summary>Whether the scanner can be reset to factory settings (<c>can_factory_reset</c>).</summary>
	[JsonPropertyName("can_factory_reset")]
	public bool? CanFactoryReset { get; init; }
}
