using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Connectors;

/// <summary>
/// A cloud connector to create (<c>POST settings/connectors</c>) or its new values (<c>PUT settings/connectors/{connector_id}</c>).
/// </summary>
public sealed class ConnectorRequest
{
	/// <summary>The connector (<c>connector</c>).</summary>
	[JsonPropertyName("connector")]
	public required ConnectorDefinition Connector { get; init; }
}
