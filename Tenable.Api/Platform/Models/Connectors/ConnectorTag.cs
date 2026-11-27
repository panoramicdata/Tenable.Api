using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Connectors;

/// <summary>A cloud resource tag a connector selects instances by.</summary>
public sealed class ConnectorTag
{
	/// <summary>The tag key (<c>key</c>).</summary>
	[JsonPropertyName("key")]
	public string? Key { get; init; }

	/// <summary>The tag value (<c>value</c>).</summary>
	[JsonPropertyName("value")]
	public string? Value { get; init; }
}
