using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Agents;

/// <summary>One agent setting to change, and its new value.</summary>
public sealed class AgentSettingChange
{
	/// <summary>The setting's API name (<c>setting</c>), such as <c>backend_log_level</c>.</summary>
	[JsonPropertyName("setting")]
	public required string Setting { get; init; }

	/// <summary>The new value (<c>value</c>), such as <c>debug</c>.</summary>
	[JsonPropertyName("value")]
	public required string Value { get; init; }
}
