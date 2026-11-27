using System.Text.Json.Serialization;
using Tenable.Api.Platform.Models.Exclusions;

namespace Tenable.Api.Platform.Models.Agents;

/// <summary>An agent exclusion to create, or its new values.</summary>
public sealed class AgentExclusionRequest
{
	/// <summary>The exclusion name (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public required string Name { get; init; }

	/// <summary>The exclusion description (<c>description</c>).</summary>
	[JsonPropertyName("description")]
	public string? Description { get; init; }

	/// <summary>
	/// When the exclusion applies (<c>schedule</c>), with its start, end, recurrence rules and time zone, all of which
	/// Tenable requires.
	/// </summary>
	[JsonPropertyName("schedule")]
	public required ExclusionSchedule Schedule { get; init; }
}
