using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Networks;

/// <summary>Scanners to move to a network (<c>POST networks/{network_id}/scanners</c>).</summary>
public sealed class NetworkScannersRequest
{
	/// <summary>The scanners' UUIDs (<c>scanner_uuids</c>).</summary>
	[JsonPropertyName("scanner_uuids")]
	public required IReadOnlyList<string> ScannerUuids { get; init; }
}
