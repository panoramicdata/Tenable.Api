using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Scanners;

/// <summary>Links or unlinks a scanner (<c>PUT scanners/{scanner_id}/link</c>).</summary>
public sealed class ScannerLinkRequest
{
	/// <summary><c>1</c> to link the scanner, <c>0</c> to unlink it (<c>link</c>).</summary>
	[JsonPropertyName("link")]
	public required int Link { get; init; }
}
