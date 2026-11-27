using System.Text.Json.Serialization;

namespace Tenable.Api.Enclave.Models;

/// <summary>The registry scans assigned to a Container Security scanner.</summary>
public sealed class ScannerJobs
{
	/// <summary>The scan IDs (<c>scan_ids</c>).</summary>
	[JsonPropertyName("scan_ids")]
	public IReadOnlyList<string> ScanIds { get; init; } = [];
}
