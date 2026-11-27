using System.Text.Json.Serialization;

namespace Tenable.Api.Enclave.Models;

/// <summary>A container image Container Security has scanned.</summary>
public sealed class ContainerImage
{
	/// <summary>The image's asset ID (<c>asset_id</c>).</summary>
	[JsonPropertyName("asset_id")]
	public string? AssetId { get; init; }

	/// <summary>The image name (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The full image reference (<c>image_url</c>).</summary>
	[JsonPropertyName("image_url")]
	public string? ImageUrl { get; init; }

	/// <summary>The registry URL (<c>registry_url</c>).</summary>
	[JsonPropertyName("registry_url")]
	public string? RegistryUrl { get; init; }

	/// <summary>The registry type (<c>registry_type</c>).</summary>
	[JsonPropertyName("registry_type")]
	public string? RegistryType { get; init; }

	/// <summary>The repository name (<c>repository_name</c>).</summary>
	[JsonPropertyName("repository_name")]
	public string? RepositoryName { get; init; }

	/// <summary>The tag the image was scanned by (<c>tag</c>).</summary>
	[JsonPropertyName("tag")]
	public string? Tag { get; init; }

	/// <summary>The image ID (<c>image_id</c>).</summary>
	[JsonPropertyName("image_id")]
	public string? ImageId { get; init; }

	/// <summary>The image digest (<c>digest</c>).</summary>
	[JsonPropertyName("digest")]
	public string? Digest { get; init; }

	/// <summary>The operating system (<c>operating_system</c>).</summary>
	[JsonPropertyName("operating_system")]
	public string? OperatingSystem { get; init; }

	/// <summary>The distribution (<c>distribution</c>).</summary>
	[JsonPropertyName("distribution")]
	public string? Distribution { get; init; }

	/// <summary>When the image was built (<c>built_at</c>).</summary>
	[JsonPropertyName("built_at")]
	public DateTimeOffset? BuiltAt { get; init; }

	/// <summary>When the image was imported (<c>imported_at</c>).</summary>
	[JsonPropertyName("imported_at")]
	public DateTimeOffset? ImportedAt { get; init; }

	/// <summary>When the image was last updated (<c>last_updated</c>).</summary>
	[JsonPropertyName("last_updated")]
	public DateTimeOffset? LastUpdated { get; init; }

	/// <summary>When the image was last scanned (<c>last_scanned</c>).</summary>
	[JsonPropertyName("last_scanned")]
	public DateTimeOffset? LastScanned { get; init; }

	/// <summary>The CPU architecture (<c>architecture</c>).</summary>
	[JsonPropertyName("architecture")]
	public string? Architecture { get; init; }

	/// <summary>The image labels (<c>image_labels</c>).</summary>
	[JsonPropertyName("image_labels")]
	public IReadOnlyList<string> ImageLabels { get; init; } = [];

	/// <summary>The exposed ports (<c>exposed_ports</c>).</summary>
	[JsonPropertyName("exposed_ports")]
	public IReadOnlyList<string> ExposedPorts { get; init; } = [];

	/// <summary>The environment variables (<c>environment_variables</c>).</summary>
	[JsonPropertyName("environment_variables")]
	public IReadOnlyList<string> EnvironmentVariables { get; init; } = [];

	/// <summary>The build commands (<c>commands</c>).</summary>
	[JsonPropertyName("commands")]
	public IReadOnlyList<string> Commands { get; init; } = [];

	/// <summary>The entry points (<c>entry_points</c>).</summary>
	[JsonPropertyName("entry_points")]
	public IReadOnlyList<string> EntryPoints { get; init; } = [];

	/// <summary>The volumes (<c>volumes</c>).</summary>
	[JsonPropertyName("volumes")]
	public IReadOnlyList<string> Volumes { get; init; } = [];

	/// <summary>Every tag of the image (<c>tags</c>).</summary>
	[JsonPropertyName("tags")]
	public IReadOnlyList<string> Tags { get; init; } = [];

	/// <summary>The image size in bytes (<c>image_size</c>).</summary>
	[JsonPropertyName("image_size")]
	public long? ImageSize { get; init; }

	/// <summary>The image size as text with units (<c>image_size_with_units</c>), such as <c>72.8 MB</c>.</summary>
	[JsonPropertyName("image_size_with_units")]
	public string? ImageSizeWithUnits { get; init; }

	/// <summary>How many vulnerabilities the image has (<c>vulns_count</c>).</summary>
	[JsonPropertyName("vulns_count")]
	public int? VulnsCount { get; init; }

	/// <summary>The base image (<c>base_image</c>).</summary>
	[JsonPropertyName("base_image")]
	public string? BaseImage { get; init; }

	/// <summary>The policy outcome (<c>policy_status</c>): <c>FAILED</c>, <c>SUCCESS</c> or <c>NOT_EVALUATED</c>.</summary>
	[JsonPropertyName("policy_status")]
	public string? PolicyStatus { get; init; }

	/// <summary>The policy evaluated (<c>policy</c>).</summary>
	[JsonPropertyName("policy")]
	public string? Policy { get; init; }

	/// <summary>The CI/CD pipeline name (<c>pipeline_name</c>).</summary>
	[JsonPropertyName("pipeline_name")]
	public string? PipelineName { get; init; }

	/// <summary>The CI/CD pipeline type (<c>pipeline_type</c>).</summary>
	[JsonPropertyName("pipeline_type")]
	public string? PipelineType { get; init; }

	/// <summary>How the image was scanned (<c>scan_source</c>).</summary>
	[JsonPropertyName("scan_source")]
	public string? ScanSource { get; init; }
}
