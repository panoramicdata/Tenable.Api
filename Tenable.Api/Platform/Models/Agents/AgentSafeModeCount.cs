using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Agents;

/// <summary>The number of agents in safe mode, in all and broken down.</summary>
public sealed class AgentSafeModeCount
{
	/// <summary>How many agents are in safe mode (<c>total</c>).</summary>
	[JsonPropertyName("total")]
	public int? Total { get; init; }

	/// <summary>The count by agent version, such as <c>10.8.3</c> (<c>by_version</c>).</summary>
	[JsonPropertyName("by_version")]
	public IReadOnlyDictionary<string, int> ByVersion { get; init; } = new Dictionary<string, int>();

	/// <summary>The count by platform, such as <c>WINDOWS</c> (<c>by_platform</c>).</summary>
	[JsonPropertyName("by_platform")]
	public IReadOnlyDictionary<string, int> ByPlatform { get; init; } = new Dictionary<string, int>();
}
