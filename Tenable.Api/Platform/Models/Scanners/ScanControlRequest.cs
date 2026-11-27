using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Scanners;

/// <summary>Stops, pauses or resumes a scan running on a scanner (<c>POST scanners/{scanner_id}/scans/{scan_uuid}/control</c>).</summary>
public sealed class ScanControlRequest
{
	/// <summary>The action (<c>action</c>).</summary>
	[JsonPropertyName("action")]
	public required ScanControlAction Action { get; init; }
}
