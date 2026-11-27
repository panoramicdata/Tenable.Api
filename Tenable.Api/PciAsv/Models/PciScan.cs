using System.Text.Json.Serialization;

namespace Tenable.Api.PciAsv.Models;

/// <summary>A PCI scan in PCI ASV.</summary>
public sealed class PciScan
{
	/// <summary>The UUID of the PCI scan (<c>uuid</c>).</summary>
	[JsonPropertyName("uuid")]
	public Guid? Uuid { get; init; }

	/// <summary>The UUID of the cardholder data environment (<c>cde.uuid</c>).</summary>
	[JsonPropertyName("cde.uuid")]
	public Guid? CdeUuid { get; init; }

	/// <summary>The name of the scan (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The type of scan, such as <c>nessus</c> (<c>scan_type</c>).</summary>
	[JsonPropertyName("scan_type")]
	public string? ScanType { get; init; }

	/// <summary>The status of the scan in the PCI ASV workbench, such as <c>complete</c> (<c>import_status</c>).</summary>
	[JsonPropertyName("import_status")]
	public string? ImportStatus { get; init; }

	/// <summary>The progress of the scan, from 0 to 100 (<c>status</c>).</summary>
	[JsonPropertyName("status")]
	public double? Status { get; init; }

	/// <summary>The number of assets scanned (<c>asset_count</c>).</summary>
	[JsonPropertyName("asset_count")]
	public long? AssetCount { get; init; }

	/// <summary>The number of PCI failures (<c>failure_count</c>).</summary>
	[JsonPropertyName("failure_count")]
	public long? FailureCount { get; init; }

	/// <summary>The number of vulnerabilities detected (<c>vulnerability_count</c>).</summary>
	[JsonPropertyName("vulnerability_count")]
	public long? VulnerabilityCount { get; init; }

	/// <summary>When the scan started (<c>started_at</c>).</summary>
	[JsonPropertyName("started_at")]
	public DateTimeOffset? StartedAt { get; init; }

	/// <summary>When the scan ended (<c>ended_at</c>).</summary>
	[JsonPropertyName("ended_at")]
	public DateTimeOffset? EndedAt { get; init; }

	/// <summary>When the scan was last updated (<c>updated_at</c>).</summary>
	[JsonPropertyName("updated_at")]
	public DateTimeOffset? UpdatedAt { get; init; }
}
