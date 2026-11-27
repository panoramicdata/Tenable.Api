using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Connectors;

/// <summary>A cloud connector as sent to create or change it.</summary>
public sealed class ConnectorDefinition : ConnectorBase
{
	/// <summary>The connector name (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	[JsonPropertyOrder(-2)]
	public required string Name { get; init; }

	/// <summary>
	/// The connector type (<c>type</c>): <c>aws</c>, <c>aws_keyless</c>, <c>aws_fa</c>, <c>azure</c>, <c>azure_fa</c>,
	/// <c>gcp</c> or <c>gcp_keyless</c>.
	/// </summary>
	[JsonPropertyName("type")]
	[JsonPropertyOrder(-1)]
	public required string Type { get; init; }
}
