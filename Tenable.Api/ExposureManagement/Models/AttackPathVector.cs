using System.Text.Json;
using System.Text.Json.Serialization;

namespace Tenable.Api.ExposureManagement.Models;

/// <summary>A top attack path (a vector) leading to a critical asset.</summary>
public sealed class AttackPathVector
{
	/// <summary>The ID of the vector (<c>vector_id</c>).</summary>
	[JsonPropertyName("vector_id")]
	public string? VectorId { get; init; }

	/// <summary>The name of the path (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>A short summary of the path (<c>summary</c>).</summary>
	[JsonPropertyName("summary")]
	public string? Summary { get; init; }

	/// <summary>Whether the path is new (<c>is_new</c>).</summary>
	[JsonPropertyName("is_new")]
	public bool? IsNew { get; init; }

	/// <summary>The priority score, from 1 to 10 (<c>priority</c>).</summary>
	[JsonPropertyName("priority")]
	public double? Priority { get; init; }

	/// <summary>The lifecycle status derived from the path's techniques, such as <c>to_do</c> (<c>path_status</c>).</summary>
	[JsonPropertyName("path_status")]
	public string? PathStatus { get; init; }

	/// <summary>The Asset Exposure Score of the first node (<c>first_aes</c>).</summary>
	[JsonPropertyName("first_aes")]
	public double? FirstAes { get; init; }

	/// <summary>The Asset Criticality Rating of the last node (<c>last_acr</c>).</summary>
	[JsonPropertyName("last_acr")]
	public double? LastAcr { get; init; }

	/// <summary>The findings on the path (<c>findings_names</c>).</summary>
	[JsonPropertyName("findings_names")]
	public IReadOnlyList<string> FindingsNames { get; init; } = [];

	/// <summary>The nodes and segments of the path; may be <see langword="null"/> (<c>path</c>).</summary>
	[JsonPropertyName("path")]
	public AttackGraphPath? Path { get; init; }

	/// <summary>The attack techniques on the path (<c>techniques</c>).</summary>
	[JsonPropertyName("techniques")]
	public IReadOnlyList<AttackPathTechnique> Techniques { get; init; } = [];

	/// <summary>The nodes on the path (<c>nodes</c>).</summary>
	[JsonPropertyName("nodes")]
	public IReadOnlyList<AttackPathNode> Nodes { get; init; } = [];

	/// <summary>The attack graph node that represents the path (<c>graph_node</c>).</summary>
	[JsonPropertyName("graph_node")]
	public AttackVectorGraphNode? GraphNode { get; init; }

	/// <summary>The mitigations that apply to the path (<c>mitigations</c>).</summary>
	[JsonPropertyName("mitigations")]
	public IReadOnlyList<JsonElement> Mitigations { get; init; } = [];
}
