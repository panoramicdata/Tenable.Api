using System.Text.Json.Serialization;
using Tenable.Api.Platform.Models.Queries;

namespace Tenable.Api.Platform.Models.Networks;

/// <summary>One page of networks (<c>GET networks</c>).</summary>
public sealed class NetworkList
{
	/// <summary>The networks (<c>networks</c>).</summary>
	[JsonPropertyName("networks")]
	public IReadOnlyList<Network> Networks { get; init; } = [];

	/// <summary>The paging state (<c>pagination</c>).</summary>
	[JsonPropertyName("pagination")]
	public ListPagination? Pagination { get; init; }
}
