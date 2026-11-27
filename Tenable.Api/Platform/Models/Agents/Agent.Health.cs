using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Agents;

public sealed partial class Agent
{
	/// <summary>
	/// The health status code (<c>health</c>): 0 healthy, 10 warning, 20 critical, 30 safe mode, 40 offline for more than
	/// 72 hours, 999 unknown.
	/// </summary>
	[JsonPropertyName("health")]
	public int? Health { get; init; }

	/// <summary>The health status (<c>health_state_name</c>), such as <c>HEALTHY</c> or <c>CRITICAL</c>.</summary>
	[JsonPropertyName("health_state_name")]
	public string? HealthStateName { get; init; }

	/// <summary>The agent's health events (<c>health_events</c>); only when getting one agent.</summary>
	[JsonPropertyName("health_events")]
	public IReadOnlyList<AgentHealthEvent> HealthEvents { get; init; } = [];

	/// <summary>The safe mode status (<c>safe_mode</c>): 0 when off, greater than 0 when on.</summary>
	[JsonPropertyName("safe_mode")]
	public int? SafeMode { get; init; }

	/// <summary>
	/// When safe mode last changed (<c>last_safe_mode</c>). Documented as a Unix timestamp; Tenable's examples are in
	/// milliseconds, so it is kept as the number sent.
	/// </summary>
	[JsonPropertyName("last_safe_mode")]
	public long? LastSafeMode { get; init; }

	/// <summary>Whether continuous assessment scanning is enabled through an agent profile (<c>fredi_status</c>).</summary>
	[JsonPropertyName("fredi_status")]
	public bool? FrediStatus { get; init; }

	/// <summary>The vulnerability scanning health (<c>nessus_scanning_health</c>): 0, 10, 20, or -1 when not enabled.</summary>
	[JsonPropertyName("nessus_scanning_health")]
	public int? NessusScanningHealth { get; init; }

	/// <summary>The continuous assessment scanning health (<c>runtime_scanning_health</c>): 0, 10, 20, or -1 when not enabled.</summary>
	[JsonPropertyName("runtime_scanning_health")]
	public int? RuntimeScanningHealth { get; init; }

	/// <summary>The agent's remote settings (<c>remote_settings</c>); only when getting one agent.</summary>
	[JsonPropertyName("remote_settings")]
	public IReadOnlyList<AgentRemoteSetting> RemoteSettings { get; init; } = [];

	/// <summary>Whether a restart is pending (<c>restart_pending</c>); only when getting one agent.</summary>
	[JsonPropertyName("restart_pending")]
	public bool? RestartPending { get; init; }
}
