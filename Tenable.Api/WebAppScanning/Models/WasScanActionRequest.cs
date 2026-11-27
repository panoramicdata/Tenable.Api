using System.Text.Json.Serialization;

namespace Tenable.Api.WebAppScanning.Models;

/// <summary>The action to apply to a scan (<c>PATCH was/v2/scans/{scan_id}</c>).</summary>
public sealed class WasScanActionRequest
{
	/// <summary>The action; it must be valid for the scan's status (<c>requested_action</c>).</summary>
	[JsonPropertyName("requested_action")]
	public required WasScanAction RequestedAction { get; init; }
}
