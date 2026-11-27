using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Connectors;

/// <summary>An OT connector, which links a Tenable OT Security deployment to Tenable Vulnerability Management.</summary>
/// <remarks>
/// Tenable documents <see cref="Created"/>, <see cref="Modified"/> and <see cref="LastAuth"/> only as 64-bit integers, without
/// saying whether they are seconds or milliseconds, so they are kept as numbers.
/// </remarks>
public sealed class OtConnector
{
	/// <summary>The connector ID (<c>id</c>).</summary>
	[JsonPropertyName("id")]
	public string? Id { get; init; }

	/// <summary>The connector name (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The connector type (<c>type</c>), <c>ot</c>.</summary>
	[JsonPropertyName("type")]
	public string? Type { get; init; }

	/// <summary>The OT product (<c>subType</c>).</summary>
	[JsonPropertyName("subType")]
	public OtConnectorSubType? SubType { get; init; }

	/// <summary>The container (<c>containerUuid</c>).</summary>
	[JsonPropertyName("containerUuid")]
	public string? ContainerUuid { get; init; }

	/// <summary>Whether the connector is on (<c>enabled</c>).</summary>
	[JsonPropertyName("enabled")]
	public bool? Enabled { get; init; }

	/// <summary>When the connector was created (<c>created</c>), as Tenable sends it.</summary>
	[JsonPropertyName("created")]
	public long? Created { get; init; }

	/// <summary>When the connector was last changed (<c>modified</c>), as Tenable sends it.</summary>
	[JsonPropertyName("modified")]
	public long? Modified { get; init; }

	/// <summary>When the connector last authenticated (<c>lastAuth</c>), as Tenable sends it.</summary>
	[JsonPropertyName("lastAuth")]
	public long? LastAuth { get; init; }

	/// <summary>The connector's token (<c>token</c>), returned only when it is created. Treat it as a secret.</summary>
	[JsonPropertyName("token")]
	public string? Token { get; init; }
}
