using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Scanners;

/// <summary>A scanner's linking key.</summary>
public sealed class ScannerKey
{
	/// <summary>The linking key (<c>key</c>). Treat it as a secret.</summary>
	[JsonPropertyName("key")]
	public string? Key { get; init; }
}
