using System.Text.Json.Serialization;

namespace Tenable.Api.Enclave.Models;

/// <summary>The registries, pipelines and clusters a Container Security grid's results come from, with counts.</summary>
public sealed class SourceTree
{
	/// <summary>The registries, by type (<c>registries</c>).</summary>
	[JsonPropertyName("registries")]
	public IReadOnlyList<SourceTreeGroup> Registries { get; init; } = [];

	/// <summary>The CI/CD pipelines, by type (<c>pipelines</c>).</summary>
	[JsonPropertyName("pipelines")]
	public IReadOnlyList<SourceTreeGroup> Pipelines { get; init; } = [];

	/// <summary>The Kubernetes clusters, by type (<c>clusters</c>).</summary>
	[JsonPropertyName("clusters")]
	public IReadOnlyList<SourceTreeGroup> Clusters { get; init; } = [];
}
