using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Agents;

/// <summary>The options of an agent instruction: restart flags, or the settings to change.</summary>
public sealed class AgentDirectiveOptions
{
	/// <summary>For a restart: restart at once, whatever the agent is doing (<c>hard</c>).</summary>
	[JsonPropertyName("hard")]
	public bool? Hard { get; init; }

	/// <summary>For a restart: wait until the scanning engine is idle (<c>idle</c>).</summary>
	[JsonPropertyName("idle")]
	public bool? Idle { get; init; }

	/// <summary>For a settings change: the settings and their new values (<c>settings</c>), at least one.</summary>
	[JsonPropertyName("settings")]
	public IReadOnlyList<AgentSettingChange>? Settings { get; init; }
}
