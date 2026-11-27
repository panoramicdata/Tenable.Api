using System.Text.Json.Serialization;
using Tenable.Api.Platform.Models.Paging;

namespace Tenable.Api.Platform.Models.Agents;

/// <summary>One page of agents.</summary>
public sealed class AgentPage
{
	/// <summary>The agents (<c>agents</c>).</summary>
	[JsonPropertyName("agents")]
	public IReadOnlyList<Agent> Agents { get; init; } = [];

	/// <summary>The paging details (<c>pagination</c>).</summary>
	[JsonPropertyName("pagination")]
	public ListPagination? Pagination { get; init; }
}
