using System.Text.Json.Serialization;

namespace Tenable.Api.ExposureManagement.Models;

/// <summary>A node of an attack path.</summary>
public sealed class AttackGraphNode
{
	/// <summary>The name of the node (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>A short description (<c>description</c>).</summary>
	[JsonPropertyName("description")]
	public string? Description { get; init; }

	/// <summary>Whether the node is built in (<c>_builtin</c>).</summary>
	[JsonPropertyName("_builtin")]
	public bool? BuiltIn { get; init; }

	/// <summary>When the node was created (<c>whencreated</c>).</summary>
	[JsonPropertyName("whencreated")]
	public DateTimeOffset? WhenCreated { get; init; }

	/// <summary>The Asset Criticality Rating (<c>acr</c>).</summary>
	[JsonPropertyName("acr")]
	public double? Acr { get; init; }

	/// <summary>The Asset Exposure Score (<c>aes</c>).</summary>
	[JsonPropertyName("aes")]
	public double? Aes { get; init; }

	/// <summary>The Asset Vulnerability Rating (<c>avr</c>).</summary>
	[JsonPropertyName("avr")]
	public double? Avr { get; init; }

	/// <summary>The Attack Path Analysis Asset Exposure Score (<c>apa_aes</c>).</summary>
	[JsonPropertyName("apa_aes")]
	public double? ApaAes { get; init; }

	/// <summary>The ID of the asset (<c>asset_id</c>).</summary>
	[JsonPropertyName("asset_id")]
	public string? AssetId { get; init; }

	/// <summary>When the node was last scanned (<c>last_scanned</c>).</summary>
	[JsonPropertyName("last_scanned")]
	public DateTimeOffset? LastScanned { get; init; }

	/// <summary>When the node was last observed (<c>last_observed</c>).</summary>
	[JsonPropertyName("last_observed")]
	public DateTimeOffset? LastObserved { get; init; }

	/// <summary>When the node was last licensed (<c>last_licensed</c>).</summary>
	[JsonPropertyName("last_licensed")]
	public DateTimeOffset? LastLicensed { get; init; }

	/// <summary>The sensors that saw the node (<c>sensors</c>).</summary>
	[JsonPropertyName("sensors")]
	public IReadOnlyList<string> Sensors { get; init; } = [];

	/// <summary>The sources of the node (<c>sources</c>).</summary>
	[JsonPropertyName("sources")]
	public IReadOnlyList<AttackGraphNodeSource> Sources { get; init; } = [];
}
