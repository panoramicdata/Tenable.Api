using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Agents;

/// <summary>
/// An instruction for agents: a restart (<see cref="AgentDirectiveType.Restart"/> with <see cref="AgentDirectiveOptions.Hard"/>
/// and <see cref="AgentDirectiveOptions.Idle"/>) or a settings change (<see cref="AgentDirectiveType.Settings"/> with
/// <see cref="AgentDirectiveOptions.Settings"/>).
/// </summary>
public sealed class AgentDirective
{
	/// <summary>The kind of instruction (<c>type</c>).</summary>
	[JsonPropertyName("type")]
	public required AgentDirectiveType Type { get; init; }

	/// <summary>The instruction's options (<c>options</c>); required for a settings change.</summary>
	[JsonPropertyName("options")]
	public AgentDirectiveOptions? Options { get; init; }
}
