using System.Text.Json.Serialization;

namespace Tenable.Api.Enclave.Models;

/// <summary>The Container Security grid whose registries, pipelines and clusters to list.</summary>
public enum SourceTreeGrid
{
	/// <summary>A value this library does not know.</summary>
	Unknown = 0,

	/// <summary>Images.</summary>
	[JsonStringEnumMemberName("images")]
	Images,

	/// <summary>Packages.</summary>
	[JsonStringEnumMemberName("packages")]
	Packages,

	/// <summary>Layers.</summary>
	[JsonStringEnumMemberName("layers")]
	Layers,

	/// <summary>Vulnerabilities.</summary>
	[JsonStringEnumMemberName("vulns")]
	Vulnerabilities
}
