using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Agents;

/// <summary>How many agents are in safe mode, by version and platform (<c>GET agents/safe-mode-summary</c>).</summary>
public sealed class AgentSafeModeSummary
{
	/// <summary>The UUID of the caller's container (<c>container_uuid</c>).</summary>
	[JsonPropertyName("container_uuid")]
	public string? ContainerUuid { get; init; }

	/// <summary>The UUID of the user who asked (<c>user_uuid</c>).</summary>
	[JsonPropertyName("user_uuid")]
	public string? UserUuid { get; init; }

	/// <summary>The cloud region of the container (<c>site</c>).</summary>
	[JsonPropertyName("site")]
	public string? Site { get; init; }

	/// <summary>The counts (<c>agent_safe_mode_count</c>).</summary>
	[JsonPropertyName("agent_safe_mode_count")]
	public AgentSafeModeCount? AgentSafeModeCount { get; init; }

	/// <summary>
	/// When the summary was produced (<c>time_stamp</c>). Documented as a Unix timestamp; Tenable's example is in
	/// milliseconds, so it is kept as the number sent.
	/// </summary>
	[JsonPropertyName("time_stamp")]
	public long? TimeStamp { get; init; }
}
