using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Agents;

/// <summary>
/// The agents a bulk task acts on: those <see cref="Criteria"/> selects, plus <see cref="Items"/>, minus
/// <see cref="NotItems"/>. The base of every bulk agent request.
/// </summary>
public class AgentBulkRequest
{
	/// <summary>The filters selecting agents (<c>criteria</c>).</summary>
	[JsonPropertyName("criteria")]
	public AgentBulkCriteria? Criteria { get; init; }

	/// <summary>Agents to include (<c>items</c>), each an agent ID (<see cref="int"/>) or UUID (<see cref="string"/>).</summary>
	[JsonPropertyName("items")]
	public IReadOnlyList<object>? Items { get; init; }

	/// <summary>Agents to leave out (<c>not_items</c>), each an agent ID (<see cref="int"/>) or UUID (<see cref="string"/>).</summary>
	[JsonPropertyName("not_items")]
	public IReadOnlyList<object>? NotItems { get; init; }
}
