using System.Text.Json.Serialization;

namespace Tenable.Api.WebAppScanning.Models;

/// <summary>A scan that was launched.</summary>
public sealed class WasScanLaunched
{
	/// <summary>The UUID of the scan (<c>scan_id</c>).</summary>
	[JsonPropertyName("scan_id")]
	public string? ScanId { get; init; }
}
