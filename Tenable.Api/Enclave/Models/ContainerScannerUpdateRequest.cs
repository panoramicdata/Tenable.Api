using System.Text.Json.Serialization;

namespace Tenable.Api.Enclave.Models;

/// <summary>Changes to a Container Security scanner (<c>PATCH public/consec/api/v1/scanners/{scanner_id}</c>).</summary>
public sealed class ContainerScannerUpdateRequest
{
	/// <summary>The new name (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The new description (<c>description</c>).</summary>
	[JsonPropertyName("description")]
	public string? Description { get; init; }

	/// <summary><see langword="true"/> to extend the token's expiry (<c>update_expiration</c>).</summary>
	[JsonPropertyName("update_expiration")]
	public bool? UpdateExpiration { get; init; }

	/// <summary><see langword="true"/> to move the scanner to the latest version (<c>update_version</c>).</summary>
	[JsonPropertyName("update_version")]
	public bool? UpdateVersion { get; init; }
}
