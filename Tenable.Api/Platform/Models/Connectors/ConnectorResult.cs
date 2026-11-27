using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Connectors;

/// <summary>One cloud connector, as Tenable wraps it.</summary>
public sealed class ConnectorResult
{
	/// <summary>The connector (<c>connector</c>).</summary>
	[JsonPropertyName("connector")]
	public Connector? Connector { get; init; }
}
