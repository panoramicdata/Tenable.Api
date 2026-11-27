using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Connectors;

/// <summary>One page of OT connectors (<c>GET sensors/{type}</c>).</summary>
public sealed class OtConnectorList
{
	/// <summary>The connectors (<c>SensorList</c>).</summary>
	[JsonPropertyName("SensorList")]
	public IReadOnlyList<OtConnector> SensorList { get; init; } = [];

	/// <summary>The key to pass as <see cref="OtConnectorListOptions.ExclusiveStartKey"/> for the next page (<c>exclusiveStartKey</c>).</summary>
	[JsonPropertyName("exclusiveStartKey")]
	public string? ExclusiveStartKey { get; init; }

	/// <summary>
	/// The sort key to pass as <see cref="OtConnectorListOptions.ExclusiveStartSortKey"/> for the next page
	/// (<c>exclusiveStartSortKey</c>).
	/// </summary>
	[JsonPropertyName("exclusiveStartSortKey")]
	public string? ExclusiveStartSortKey { get; init; }
}
