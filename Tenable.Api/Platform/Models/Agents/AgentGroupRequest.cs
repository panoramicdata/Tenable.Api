using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Agents;

/// <summary>The name of an agent group to create or rename.</summary>
public sealed class AgentGroupRequest
{
	/// <summary>The group name (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public required string Name { get; init; }
}
