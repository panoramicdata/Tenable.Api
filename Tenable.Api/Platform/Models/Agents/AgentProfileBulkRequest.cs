using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Agents;

/// <summary>The agents to assign to a profile, or to remove from their profile.</summary>
public sealed class AgentProfileBulkRequest : AgentBulkRequest
{
	/// <summary>
	/// The UUID of the agent profile to assign (<c>profile_uuid</c>); <see langword="null"/> removes the agents from their
	/// profile.
	/// </summary>
	[JsonPropertyName("profile_uuid")]
	public string? ProfileUuid { get; init; }
}
