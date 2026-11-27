using System.Text.Json.Serialization;

namespace Tenable.Api.Enclave.Models;

/// <summary>A new Container Security scanner (<c>POST public/consec/api/v1/scanners</c>).</summary>
public sealed class ContainerScannerCreateRequest
{
	/// <summary>The scanner name (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public required string Name { get; init; }

	/// <summary>The Kubernetes cluster name (<c>cluster_name</c>), for a deployment assessment scanner.</summary>
	[JsonPropertyName("cluster_name")]
	public string? ClusterName { get; init; }

	/// <summary>The kind of scanner (<c>scanner_type</c>).</summary>
	[JsonPropertyName("scanner_type")]
	public ContainerScannerType? ScannerType { get; init; }

	/// <summary>The description (<c>description</c>).</summary>
	[JsonPropertyName("description")]
	public string? Description { get; init; }

	/// <summary>
	/// The platform the scanner will run on (<c>platform</c>): <c>DARWIN_AMD64</c>, <c>DARWIN_ARM64</c>, <c>LINUX_AMD64</c>,
	/// <c>LINUX_ARM64</c> or <c>WINDOWS_AMD64</c>.
	/// </summary>
	[JsonPropertyName("platform")]
	public string? Platform { get; init; }
}
