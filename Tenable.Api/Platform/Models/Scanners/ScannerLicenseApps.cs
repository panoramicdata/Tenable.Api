using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Scanners;

/// <summary>The Tenable products a scanner's licence includes.</summary>
public sealed class ScannerLicenseApps
{
	/// <summary>The products, as Tenable lists them (<c>type</c>).</summary>
	[JsonPropertyName("type")]
	public string? Type { get; init; }

	/// <summary>Container Security (<c>consec</c>).</summary>
	[JsonPropertyName("consec")]
	public ScannerAppLicense? Consec { get; init; }

	/// <summary>Web App Scanning (<c>was</c>).</summary>
	[JsonPropertyName("was")]
	public ScannerAppLicense? Was { get; init; }
}
