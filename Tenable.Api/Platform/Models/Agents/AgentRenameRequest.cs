using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Agents;

/// <summary>An agent's new name (<c>PATCH scanners/null/agents/{agent_id}</c>).</summary>
public sealed class AgentRenameRequest
{
	/// <summary>The new name (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public required string Name { get; init; }
}
