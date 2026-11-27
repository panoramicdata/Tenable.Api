using System.Text.Json.Serialization;
using Tenable.Api.Platform.Models.Queries;

namespace Tenable.Api.Platform.Models.Connectors;

/// <summary>One page of cloud connectors (<c>GET settings/connectors</c>).</summary>
public sealed class ConnectorList
{
	/// <summary>The connectors (<c>connectors</c>).</summary>
	[JsonPropertyName("connectors")]
	public IReadOnlyList<Connector> Connectors { get; init; } = [];

	/// <summary>The paging state (<c>pagination</c>).</summary>
	[JsonPropertyName("pagination")]
	public ListPagination? Pagination { get; init; }
}
