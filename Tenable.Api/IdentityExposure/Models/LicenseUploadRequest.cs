using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>A license to install (<c>POST api/license</c>).</summary>
public sealed class LicenseUploadRequest
{
	/// <summary>The license (<c>license</c>).</summary>
	[JsonPropertyName("license")]
	public required string License { get; init; }
}
