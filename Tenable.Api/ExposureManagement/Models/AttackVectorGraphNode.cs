using System.Text.Json;
using System.Text.Json.Serialization;

namespace Tenable.Api.ExposureManagement.Models;

/// <summary>The attack graph node that represents an attack path.</summary>
public sealed class AttackVectorGraphNode
{
	/// <summary>The internal ID of the node (<c>_id</c>).</summary>
	[JsonPropertyName("_id")]
	public long? Id { get; init; }

	/// <summary>The graph labels, such as <c>Vector</c> (<c>_labels</c>).</summary>
	[JsonPropertyName("_labels")]
	public IReadOnlyList<string> Labels { get; init; } = [];

	/// <summary>When the node was created (<c>_created</c>).</summary>
	[JsonPropertyName("_created")]
	public DateTimeOffset? Created { get; init; }

	/// <summary>When the node last changed (<c>_changed</c>).</summary>
	[JsonPropertyName("_changed")]
	public DateTimeOffset? Changed { get; init; }

	/// <summary>When the node was last confirmed present (<c>_actual</c>).</summary>
	[JsonPropertyName("_actual")]
	public DateTimeOffset? Actual { get; init; }

	/// <summary>The node type (<c>type</c>).</summary>
	[JsonPropertyName("type")]
	public string? Type { get; init; }

	/// <summary>The node type as the user interface shows it (<c>display_type</c>).</summary>
	[JsonPropertyName("display_type")]
	public string? DisplayType { get; init; }

	/// <summary>The name of the path (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The fully qualified name (<c>full_name</c>).</summary>
	[JsonPropertyName("full_name")]
	public string? FullName { get; init; }

	/// <summary>What an attacker achieves along the path (<c>summary</c>).</summary>
	[JsonPropertyName("summary")]
	public string? Summary { get; init; }

	/// <summary>The ID of the vector (<c>vector_id</c>).</summary>
	[JsonPropertyName("vector_id")]
	public string? VectorId { get; init; }

	/// <summary>The UUIDs of the assets on the path, comma-separated (<c>asset_ids</c>).</summary>
	[JsonPropertyName("asset_ids")]
	public string? AssetIds { get; init; }

	/// <summary>The remediation status (<c>path_status</c>).</summary>
	[JsonPropertyName("path_status")]
	public string? PathStatus { get; init; }

	/// <summary>The priority score, from 1 to 10 (<c>priority</c>).</summary>
	[JsonPropertyName("priority")]
	public double? Priority { get; init; }

	/// <summary>Whether the path ends at a crown jewel (<c>is_crown_jewel</c>).</summary>
	[JsonPropertyName("is_crown_jewel")]
	public bool? IsCrownJewel { get; init; }

	/// <summary>Whether a mitigation applies (<c>has_mitigation</c>).</summary>
	[JsonPropertyName("has_mitigation")]
	public bool? HasMitigation { get; init; }

	/// <summary>The data sources, such as <c>NESSUS</c> (<c>providers</c>).</summary>
	[JsonPropertyName("providers")]
	public IReadOnlyList<string> Providers { get; init; } = [];

	/// <summary>The nodes on the path, each as JSON text (<c>related_nodes</c>).</summary>
	[JsonPropertyName("related_nodes")]
	public IReadOnlyList<string> RelatedNodes { get; init; } = [];

	/// <summary>The mitigations that apply (<c>mitigations</c>).</summary>
	[JsonPropertyName("mitigations")]
	public IReadOnlyList<JsonElement> Mitigations { get; init; } = [];
}
