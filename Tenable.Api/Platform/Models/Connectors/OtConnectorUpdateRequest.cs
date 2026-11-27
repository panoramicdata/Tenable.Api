using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Connectors;

/// <summary>Changes to an OT connector (<c>PUT sensors/{type}/{id}</c>); fields left <see langword="null"/> are not sent.</summary>
public sealed class OtConnectorUpdateRequest
{
	/// <summary>The new name (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The OT product (<c>subType</c>).</summary>
	[JsonPropertyName("subType")]
	public OtConnectorSubType? SubType { get; init; }

	/// <summary>Whether the connector is on (<c>enabled</c>).</summary>
	[JsonPropertyName("enabled")]
	public bool? Enabled { get; init; }
}
