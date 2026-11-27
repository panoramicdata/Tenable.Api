using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Agents;

/// <summary>The agent exclusions (<c>GET scanners/null/agents/exclusions</c>).</summary>
public sealed class AgentExclusionList
{
	/// <summary>The exclusions (<c>exclusions</c>).</summary>
	[JsonPropertyName("exclusions")]
	public IReadOnlyList<AgentExclusion> Exclusions { get; init; } = [];
}
