using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Agents;

/// <summary>Automatic unlinking of agents that stop communicating.</summary>
public sealed class AgentAutoUnlink
{
	/// <summary>Whether inactive agents are unlinked automatically (<c>enabled</c>).</summary>
	[JsonPropertyName("enabled")]
	public bool? Enabled { get; init; }

	/// <summary>How many days of inactivity expire an agent, 1 to 365 (<c>expiration</c>).</summary>
	[JsonPropertyName("expiration")]
	public int? Expiration { get; init; }
}
