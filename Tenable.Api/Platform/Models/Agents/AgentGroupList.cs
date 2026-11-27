using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Agents;

/// <summary>A list of agent groups (<c>GET scanners/null/agent-groups</c>, and the answer to a rename).</summary>
public sealed class AgentGroupList
{
	/// <summary>The groups (<c>groups</c>).</summary>
	[JsonPropertyName("groups")]
	public IReadOnlyList<AgentGroup> Groups { get; init; } = [];
}
