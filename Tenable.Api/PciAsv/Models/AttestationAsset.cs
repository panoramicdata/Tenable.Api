using System.Text.Json.Serialization;

namespace Tenable.Api.PciAsv.Models;

/// <summary>An asset attested in a PCI attestation.</summary>
public sealed class AttestationAsset
{
	/// <summary>The UUID of the PCI asset (<c>uuid</c>).</summary>
	[JsonPropertyName("uuid")]
	public Guid? Uuid { get; init; }

	/// <summary>The UUID of the attestation (<c>attestation_uuid</c>).</summary>
	[JsonPropertyName("attestation_uuid")]
	public Guid? AttestationUuid { get; init; }

	/// <summary>The name of the asset (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The IP address of the asset (<c>address</c>).</summary>
	[JsonPropertyName("address")]
	public string? Address { get; init; }

	/// <summary>The fully qualified domain name of the asset (<c>fqdn</c>).</summary>
	[JsonPropertyName("fqdn")]
	public string? Fqdn { get; init; }

	/// <summary>The asset's operating system (<c>operating_system</c>).</summary>
	[JsonPropertyName("operating_system")]
	public string? OperatingSystem { get; init; }

	/// <summary>Whether the asset is excluded (<c>excluded</c>).</summary>
	[JsonPropertyName("excluded")]
	public bool? Excluded { get; init; }

	/// <summary>The number of failures for the asset (<c>failure_count</c>).</summary>
	[JsonPropertyName("failure_count")]
	public long? FailureCount { get; init; }

	/// <summary>The number of undisputed failures for the asset (<c>undisputed_failure_count</c>).</summary>
	[JsonPropertyName("undisputed_failure_count")]
	public long? UndisputedFailureCount { get; init; }

	/// <summary>The UUID of the scan (<c>scan_uuid</c>).</summary>
	[JsonPropertyName("scan_uuid")]
	public Guid? ScanUuid { get; init; }

	/// <summary>The name of the scan (<c>scan_name</c>).</summary>
	[JsonPropertyName("scan_name")]
	public string? ScanName { get; init; }

	/// <summary>When the scan ended (<c>scan_date</c>).</summary>
	[JsonPropertyName("scan_date")]
	public DateTimeOffset? ScanDate { get; init; }
}
