using System.Text.Json.Serialization;

namespace Tenable.Api.PciAsv.Models;

/// <summary>A page of PCI scans.</summary>
public sealed class PciScanList : PciAsvPage
{
	/// <summary>The scans (<c>scans</c>).</summary>
	[JsonPropertyName("scans")]
	public IReadOnlyList<PciScan> Scans { get; init; } = [];
}
