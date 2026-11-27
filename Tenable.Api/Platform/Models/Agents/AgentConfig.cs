using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Agents;

/// <summary>
/// The global agent settings (<c>scanners/null/agents/config</c>). When updating, <see langword="null"/> properties are not
/// sent and keep their current values.
/// </summary>
public sealed class AgentConfig
{
	/// <summary>Automatic unlinking of inactive agents (<c>auto_unlink</c>).</summary>
	[JsonPropertyName("auto_unlink")]
	public AgentAutoUnlink? AutoUnlink { get; init; }

	/// <summary>The limit on agents updating at once (<c>concurrent_update</c>).</summary>
	[JsonPropertyName("concurrent_update")]
	public AgentConcurrentUpdate? ConcurrentUpdate { get; init; }

	/// <summary>Whether agents receive software updates, subject to agent exclusions (<c>software_update</c>).</summary>
	[JsonPropertyName("software_update")]
	public bool? SoftwareUpdate { get; init; }

	/// <summary>Whether hybrid scanning is enabled for agents (<c>hybrid_scanning_enabled</c>).</summary>
	[JsonPropertyName("hybrid_scanning_enabled")]
	public bool? HybridScanningEnabled { get; init; }
}
