using System.Text.Json.Serialization;

namespace Tenable.Api.Enclave.Models;

/// <summary>One registry, pipeline or cluster in a <see cref="SourceTree"/>.</summary>
public sealed class SourceTreeItem
{
	/// <summary>The registry URL (<c>url</c>), for a registry.</summary>
	[JsonPropertyName("url")]
	public string? Url { get; init; }

	/// <summary>The pipeline name (<c>name</c>), for a pipeline.</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The cluster name (<c>cluster_name</c>), for a cluster.</summary>
	[JsonPropertyName("cluster_name")]
	public string? ClusterName { get; init; }

	/// <summary>How many results come from this source (<c>count</c>).</summary>
	[JsonPropertyName("count")]
	public long? Count { get; init; }
}
