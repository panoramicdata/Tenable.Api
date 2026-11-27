using System.Text.Json.Serialization;

namespace Tenable.Api.ExposureManagement.Models;

/// <summary>Connector sync logs.</summary>
public sealed class ConnectorLogList
{
	/// <summary>The sync logs (<c>items</c>).</summary>
	[JsonPropertyName("items")]
	public IReadOnlyList<ConnectorSyncLog> Items { get; init; } = [];

	/// <summary>The total number of matching logs (<c>total_count</c>).</summary>
	[JsonPropertyName("total_count")]
	public int? TotalCount { get; init; }
}
