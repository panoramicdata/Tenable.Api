using System.Text.Json.Serialization;

namespace Tenable.Api.Enclave.Models;

/// <summary>
/// A row of the image layers export: a package in a layer of an image, with the layer's and the package's vulnerability
/// counts, paired by severity.
/// </summary>
public sealed class ImageLayerExportItem : ImagePackageExportBase
{
	/// <summary>The layer ID (<c>layer_id</c>).</summary>
	[JsonPropertyName("layer_id")]
	public string? LayerId { get; init; }

	/// <summary>The command that created the layer (<c>info</c>).</summary>
	[JsonPropertyName("info")]
	public string? Info { get; init; }

	/// <summary>The layer digest (<c>layer_digest</c>).</summary>
	[JsonPropertyName("layer_digest")]
	public string? LayerDigest { get; init; }

	/// <summary>Critical vulnerabilities in the layer (<c>layer_critical_vulns_count</c>).</summary>
	[JsonPropertyName("layer_critical_vulns_count")]
	public int? LayerCriticalVulnsCount { get; init; }

	/// <summary>Critical vulnerabilities in the package (<c>package_critical_vulns_count</c>).</summary>
	[JsonPropertyName("package_critical_vulns_count")]
	public int? PackageCriticalVulnsCount { get; init; }

	/// <summary>High vulnerabilities in the layer (<c>layer_high_vulns_count</c>).</summary>
	[JsonPropertyName("layer_high_vulns_count")]
	public int? LayerHighVulnsCount { get; init; }

	/// <summary>High vulnerabilities in the package (<c>package_high_vulns_count</c>).</summary>
	[JsonPropertyName("package_high_vulns_count")]
	public int? PackageHighVulnsCount { get; init; }

	/// <summary>Medium vulnerabilities in the layer (<c>layer_medium_vulns_count</c>).</summary>
	[JsonPropertyName("layer_medium_vulns_count")]
	public int? LayerMediumVulnsCount { get; init; }

	/// <summary>Medium vulnerabilities in the package (<c>package_medium_vulns_count</c>).</summary>
	[JsonPropertyName("package_medium_vulns_count")]
	public int? PackageMediumVulnsCount { get; init; }

	/// <summary>Low vulnerabilities in the layer (<c>layer_low_vulns_count</c>).</summary>
	[JsonPropertyName("layer_low_vulns_count")]
	public int? LayerLowVulnsCount { get; init; }

	/// <summary>Low vulnerabilities in the package (<c>package_low_vulns_count</c>).</summary>
	[JsonPropertyName("package_low_vulns_count")]
	public int? PackageLowVulnsCount { get; init; }

	/// <summary>Vulnerabilities of every severity in the layer (<c>layer_total_vulns_count</c>).</summary>
	[JsonPropertyName("layer_total_vulns_count")]
	public int? LayerTotalVulnsCount { get; init; }

	/// <summary>Vulnerabilities of every severity in the package (<c>package_total_vulns_count</c>).</summary>
	[JsonPropertyName("package_total_vulns_count")]
	public int? PackageTotalVulnsCount { get; init; }
}
