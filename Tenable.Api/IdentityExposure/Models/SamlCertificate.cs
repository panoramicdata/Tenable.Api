using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>A newly generated SAML encryption certificate.</summary>
public sealed class SamlCertificate
{
	/// <summary>The self-signed certificate that Tenable Identity Exposure uses for SAML authentication (<c>encryptionCertificate</c>).</summary>
	[JsonPropertyName("encryptionCertificate")]
	public string? EncryptionCertificate { get; init; }
}
