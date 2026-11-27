using System.Text.Json.Serialization;
using Tenable.Api.Platform.Models.Licensing;

namespace Tenable.Api.Platform.Models.Scanners;

/// <summary>The licence a scanner reports.</summary>
public sealed class ScannerLicense : LicenseBase
{
	/// <summary>The other Tenable products licensed (<c>apps</c>).</summary>
	[JsonPropertyName("apps")]
	public ScannerLicenseApps? Apps { get; init; }
}
