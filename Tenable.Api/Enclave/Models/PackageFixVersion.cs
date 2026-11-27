using System.Text.Json.Serialization;

namespace Tenable.Api.Enclave.Models;

/// <summary>A package version that fixes vulnerabilities.</summary>
public sealed class PackageFixVersion
{
	/// <summary>The package name (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The installed version (<c>version</c>).</summary>
	[JsonPropertyName("version")]
	public string? Version { get; init; }

	/// <summary>The version with the fix (<c>fixed_version</c>).</summary>
	[JsonPropertyName("fixed_version")]
	public string? FixedVersion { get; init; }

	/// <summary>The CVEs it fixes (<c>cves</c>), as Tenable writes them.</summary>
	[JsonPropertyName("cves")]
	public string? Cves { get; init; }
}
