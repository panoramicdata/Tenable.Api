using System.Text.Json.Serialization;

namespace Tenable.Api.Mssp.Models;

/// <summary>The licence usage of the MSSP account.</summary>
public sealed class MsspLicense
{
	/// <summary>The number of licences in use (<c>license_used</c>).</summary>
	[JsonPropertyName("license_used")]
	public long? LicenseUsed { get; init; }

	/// <summary>The number of licences purchased (<c>license_purchased</c>).</summary>
	[JsonPropertyName("license_purchased")]
	public long? LicensePurchased { get; init; }
}
