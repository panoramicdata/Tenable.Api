using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Agents;

/// <summary>One health event of an agent.</summary>
public sealed class AgentHealthEvent
{
	/// <summary>
	/// The event code (<c>identifier</c>), such as 100 (system disk usage), 200 (plugin disk usage), 201 (plugin update),
	/// 202 (plugin integrity), 203 (plugin compilation) or 999 (unknown).
	/// </summary>
	[JsonPropertyName("identifier")]
	public int? Identifier { get; init; }

	/// <summary>The event's readable name (<c>identifier_name</c>).</summary>
	[JsonPropertyName("identifier_name")]
	public string? IdentifierName { get; init; }

	/// <summary>The health status code (<c>state</c>): 0 healthy, 10 warning, 20 critical, 30 safe mode, 40 offline, 999 unknown.</summary>
	[JsonPropertyName("state")]
	public int? State { get; init; }

	/// <summary>The health status (<c>state_name</c>), such as <c>HEALTHY</c>.</summary>
	[JsonPropertyName("state_name")]
	public string? StateName { get; init; }

	/// <summary>When the event was recorded, in Unix milliseconds (<c>state_time</c>).</summary>
	[JsonPropertyName("state_time")]
	public long? StateTime { get; init; }

	/// <summary>The event description (<c>details</c>).</summary>
	[JsonPropertyName("details")]
	public string? Details { get; init; }

	/// <summary>Whether the event is muted in the user interface (<c>muted</c>).</summary>
	[JsonPropertyName("muted")]
	public bool? Muted { get; init; }

	/// <summary>The previous health status code (<c>previous_state</c>).</summary>
	[JsonPropertyName("previous_state")]
	public int? PreviousState { get; init; }

	/// <summary>The previous health status (<c>previous_state_name</c>).</summary>
	[JsonPropertyName("previous_state_name")]
	public string? PreviousStateName { get; init; }

	/// <summary>When the agent entered the previous state, in Unix milliseconds (<c>previous_state_time</c>).</summary>
	[JsonPropertyName("previous_state_time")]
	public long? PreviousStateTime { get; init; }

	/// <summary>The previous event's description (<c>previous_details</c>).</summary>
	[JsonPropertyName("previous_details")]
	public string? PreviousDetails { get; init; }
}
