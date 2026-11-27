using System.Text.Json.Serialization;
using Tenable.Api.Platform.Models.Exclusions;

namespace Tenable.Api.Platform.Models.Agents;

/// <summary>An agent exclusion: a schedule during which agents do not scan.</summary>
public sealed class AgentExclusion : ExclusionBase
{
	/// <summary>Whether agent software updates are blocked while the exclusion applies (<c>core_updates_blocked</c>).</summary>
	[JsonPropertyName("core_updates_blocked")]
	public bool? CoreUpdatesBlocked { get; init; }
}
