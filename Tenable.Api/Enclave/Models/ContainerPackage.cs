using System.Text.Json.Serialization;

namespace Tenable.Api.Enclave.Models;

/// <summary>A software package Container Security has found in container images.</summary>
public sealed class ContainerPackage : GridItemBase
{
	/// <summary>The package ID (<c>package_id</c>).</summary>
	[JsonPropertyName("package_id")]
	public string? PackageId { get; init; }

	/// <summary>The package name (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The package version (<c>version</c>).</summary>
	[JsonPropertyName("version")]
	public string? Version { get; init; }

	/// <summary>The package type (<c>type</c>), such as <c>deb</c> or <c>npm</c>.</summary>
	[JsonPropertyName("type")]
	public string? Type { get; init; }

	/// <summary>The package's vulnerabilities by severity (<c>vulns</c>).</summary>
	[JsonPropertyName("vulns")]
	public SeverityCounts? Vulns { get; init; }

	/// <summary>How many vulnerabilities the package has (<c>vulns_count</c>).</summary>
	[JsonPropertyName("vulns_count")]
	public int? VulnsCount { get; init; }

	/// <summary>The layers that install the package (<c>layer_ids</c>).</summary>
	[JsonPropertyName("layer_ids")]
	public IReadOnlyList<string> LayerIds { get; init; } = [];

	/// <summary>The versions that fix the package's vulnerabilities (<c>fix_versions</c>).</summary>
	[JsonPropertyName("fix_versions")]
	public IReadOnlyList<PackageFixVersion> FixVersions { get; init; } = [];
}
