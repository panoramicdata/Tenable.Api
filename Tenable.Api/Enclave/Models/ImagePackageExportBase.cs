using System.Text.Json.Serialization;

namespace Tenable.Api.Enclave.Models;

/// <summary>The fields of an image export row that name an image and a package in it.</summary>
public abstract class ImagePackageExportBase
{
	/// <summary>The image's asset ID (<c>asset_id</c>).</summary>
	[JsonPropertyName("asset_id")]
	public string? AssetId { get; init; }

	/// <summary>The package ID (<c>package_id</c>).</summary>
	[JsonPropertyName("package_id")]
	public string? PackageId { get; init; }

	/// <summary>The package name (<c>package_name</c>).</summary>
	[JsonPropertyName("package_name")]
	public string? PackageName { get; init; }

	/// <summary>The package version (<c>version</c>).</summary>
	[JsonPropertyName("version")]
	public string? Version { get; init; }

	/// <summary>The package type (<c>type</c>).</summary>
	[JsonPropertyName("type")]
	public string? Type { get; init; }
}
