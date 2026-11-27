using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Scanners;

/// <summary>The scanner groups (<c>GET scanner-groups</c>).</summary>
public sealed class ScannerGroupList
{
	/// <summary>The groups (<c>scanner_pools</c>).</summary>
	[JsonPropertyName("scanner_pools")]
	public IReadOnlyList<ScannerGroup> ScannerPools { get; init; } = [];
}
