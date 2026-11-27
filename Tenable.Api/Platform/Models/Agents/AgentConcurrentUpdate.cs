using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Agents;

/// <summary>The limit on how many agents update plugins at once.</summary>
public sealed class AgentConcurrentUpdate
{
	/// <summary>Whether the limit applies (<c>enabled</c>).</summary>
	[JsonPropertyName("enabled")]
	public bool? Enabled { get; init; }

	/// <summary>The most agents updating at once, 0 to 2,500 (<c>max_concurrent_update</c>); 0 stops updates.</summary>
	[JsonPropertyName("max_concurrent_update")]
	public int? MaxConcurrentUpdate { get; init; }
}
