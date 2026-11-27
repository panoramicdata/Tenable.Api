using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Agents;

/// <summary>The ID and name of an agent group an agent belongs to.</summary>
public sealed class AgentGroupSummary
{
	/// <summary>The group ID (<c>id</c>).</summary>
	[JsonPropertyName("id")]
	public int? Id { get; init; }

	/// <summary>The group name (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }
}
