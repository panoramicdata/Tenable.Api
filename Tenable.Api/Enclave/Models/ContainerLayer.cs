using System.Text.Json.Serialization;

namespace Tenable.Api.Enclave.Models;

/// <summary>A container image layer Container Security has found.</summary>
public sealed class ContainerLayer : GridItemBase
{
	/// <summary>The layer ID (<c>layer_id</c>).</summary>
	[JsonPropertyName("layer_id")]
	public string? LayerId { get; init; }

	/// <summary>The asset ID of an image containing the layer (<c>asset_id</c>).</summary>
	[JsonPropertyName("asset_id")]
	public string? AssetId { get; init; }

	/// <summary>The IDs of the packages the layer installs (<c>package_ids</c>).</summary>
	[JsonPropertyName("package_ids")]
	public IReadOnlyList<string> PackageIds { get; init; } = [];

	/// <summary>The layer's position in an image (<c>layer_index</c>).</summary>
	[JsonPropertyName("layer_index")]
	public int? LayerIndex { get; init; }

	/// <summary>The layer's positions in the images containing it (<c>layer_indexes</c>).</summary>
	[JsonPropertyName("layer_indexes")]
	public IReadOnlyList<int> LayerIndexes { get; init; } = [];

	/// <summary>The command that created the layer (<c>info</c>).</summary>
	[JsonPropertyName("info")]
	public string? Info { get; init; }

	/// <summary>The layer size in bytes (<c>size</c>).</summary>
	[JsonPropertyName("size")]
	public long? Size { get; init; }

	/// <summary>The layer digest (<c>digest</c>).</summary>
	[JsonPropertyName("digest")]
	public string? Digest { get; init; }

	/// <summary>The layer's vulnerabilities by severity (<c>vulns</c>).</summary>
	[JsonPropertyName("vulns")]
	public SeverityCounts? Vulns { get; init; }

	/// <summary>How many vulnerabilities the layer has (<c>vulns_count</c>).</summary>
	[JsonPropertyName("vulns_count")]
	public int? VulnsCount { get; init; }

	/// <summary>When the layer was first found (<c>created_at</c>).</summary>
	[JsonPropertyName("created_at")]
	public DateTimeOffset? CreatedAt { get; init; }
}
