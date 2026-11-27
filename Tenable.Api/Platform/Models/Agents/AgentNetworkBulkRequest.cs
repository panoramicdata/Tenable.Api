using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Agents;

/// <summary>The agents to add to or remove from a network, and the network.</summary>
public sealed class AgentNetworkBulkRequest : AgentBulkRequest
{
	/// <summary>The network UUID (<c>network_uuid</c>).</summary>
	[JsonPropertyName("network_uuid")]
	public required string NetworkUuid { get; init; }
}
