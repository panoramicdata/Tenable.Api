using System.Text.Json.Serialization;

namespace Tenable.Api.Enclave.Models;

/// <summary>A software bill of materials of Container Security images (<c>POST public/consec/api/v1/exports/sbom</c>).</summary>
public sealed class SbomRequest
{
	/// <summary>The report name (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The CycloneDX specification version (<c>cyclone_dx_version</c>), such as <c>1.5</c>.</summary>
	[JsonPropertyName("cyclone_dx_version")]
	public string? CycloneDxVersion { get; init; }

	/// <summary>The file format (<c>cyclone_dx_format</c>).</summary>
	[JsonPropertyName("cyclone_dx_format")]
	public SbomFormat? CycloneDxFormat { get; init; }

	/// <summary>The images' asset IDs (<c>asset_ids</c>).</summary>
	[JsonPropertyName("asset_ids")]
	public IReadOnlyList<Guid>? AssetIds { get; init; }
}
