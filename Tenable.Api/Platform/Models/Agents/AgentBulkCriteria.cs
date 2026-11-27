using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Agents;

/// <summary>The filters that select the agents a bulk task acts on.</summary>
public sealed class AgentBulkCriteria
{
	/// <summary>Whether to match every agent (<c>all_agents</c>).</summary>
	[JsonPropertyName("all_agents")]
	public bool? AllAgents { get; init; }

	/// <summary>Text to match against every text attribute of an agent (<c>wildcard</c>).</summary>
	[JsonPropertyName("wildcard")]
	public string? Wildcard { get; init; }

	/// <summary>Filter conditions (<c>filters</c>), such as <c>name:match:laptop</c> or <c>core_version:lt:10.0.0</c>.</summary>
	[JsonPropertyName("filters")]
	public IReadOnlyList<string>? Filters { get; init; }

	/// <summary>How the filters combine (<c>filter_type</c>): <c>and</c> or <c>or</c>.</summary>
	[JsonPropertyName("filter_type")]
	public string? FilterType { get; init; }

	/// <summary>Filters always added as <c>and</c> conditions (<c>hardcoded_filters</c>).</summary>
	[JsonPropertyName("hardcoded_filters")]
	public IReadOnlyList<string>? HardcodedFilters { get; init; }
}
