using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Connectors;

/// <summary>A new OT connector (<c>POST sensors</c>).</summary>
public sealed class OtConnectorCreateRequest
{
	/// <summary>The connector name (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public required string Name { get; init; }

	/// <summary>The OT product (<c>subType</c>).</summary>
	[JsonPropertyName("subType")]
	public required OtConnectorSubType SubType { get; init; }

	/// <summary>Whether the connector is on (<c>enabled</c>).</summary>
	[JsonPropertyName("enabled")]
	public required bool Enabled { get; init; }
}
