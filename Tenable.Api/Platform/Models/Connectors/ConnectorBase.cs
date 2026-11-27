using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Connectors;

/// <summary>The fields shared by a cloud connector as read and as sent.</summary>
public abstract class ConnectorBase
{
	/// <summary>The network the connector's assets belong to (<c>network_uuid</c>); all zeros for the default network.</summary>
	[JsonPropertyName("network_uuid")]
	public string? NetworkUuid { get; init; }

	/// <summary>The cloud account settings (<c>params</c>); which fields apply depends on the connector type.</summary>
	[JsonPropertyName("params")]
	public ConnectorParams? Params { get; init; }

	/// <summary>How often the connector imports (<c>schedule</c>).</summary>
	[JsonPropertyName("schedule")]
	public ConnectorSchedule? Schedule { get; init; }
}
