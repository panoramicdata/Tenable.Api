using System.Text.Json.Serialization;

namespace Tenable.Api.Enclave.Models;

/// <summary>The fields shared by Container Security layers, packages and vulnerabilities: where they were found.</summary>
public abstract class GridItemBase
{
	/// <summary>How many images contain it (<c>images_count</c>).</summary>
	[JsonPropertyName("images_count")]
	public long? ImagesCount { get; init; }

	/// <summary>The registries of those images (<c>registry_urls</c>).</summary>
	[JsonPropertyName("registry_urls")]
	public IReadOnlyList<string> RegistryUrls { get; init; } = [];

	/// <summary>The asset IDs of those images (<c>asset_ids</c>).</summary>
	[JsonPropertyName("asset_ids")]
	public IReadOnlyList<string> AssetIds { get; init; } = [];

	/// <summary>When it was last seen (<c>last_seen</c>).</summary>
	[JsonPropertyName("last_seen")]
	public DateTimeOffset? LastSeen { get; init; }

	/// <summary>How the images were scanned (<c>scan_sources</c>).</summary>
	[JsonPropertyName("scan_sources")]
	public IReadOnlyList<string?> ScanSources { get; init; } = [];

	/// <summary>The registry types (<c>registry_types</c>).</summary>
	[JsonPropertyName("registry_types")]
	public IReadOnlyList<string?> RegistryTypes { get; init; } = [];

	/// <summary>The CI/CD pipeline types (<c>pipeline_types</c>).</summary>
	[JsonPropertyName("pipeline_types")]
	public IReadOnlyList<string?> PipelineTypes { get; init; } = [];

	/// <summary>The CI/CD pipeline names (<c>pipeline_names</c>).</summary>
	[JsonPropertyName("pipeline_names")]
	public IReadOnlyList<string?> PipelineNames { get; init; } = [];
}
