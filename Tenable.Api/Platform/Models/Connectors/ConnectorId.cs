using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Connectors;

/// <summary>The ID of a changed cloud connector.</summary>
public sealed class ConnectorId
{
	/// <summary>The connector ID (<c>id</c>).</summary>
	[JsonPropertyName("id")]
	public string? Id { get; init; }
}
