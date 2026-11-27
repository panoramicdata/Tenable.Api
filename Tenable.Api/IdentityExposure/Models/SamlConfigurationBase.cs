using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>The SAML single sign-on settings that can be both read and changed.</summary>
public abstract class SamlConfigurationBase
{
	/// <summary>Whether SAML authentication is enabled (<c>enabled</c>).</summary>
	[JsonPropertyName("enabled")]
	public bool? Enabled { get; init; }

	/// <summary>The URL of the identity provider's SAML server (<c>providerLoginUrl</c>).</summary>
	[JsonPropertyName("providerLoginUrl")]
	public string? ProviderLoginUrl { get; init; }

	/// <summary>The certificate of the trusted certificate authority (CA) that signed the SAML server's certificate, in PEM format (<c>signatureCertificate</c>).</summary>
	[JsonPropertyName("signatureCertificate")]
	public string? SignatureCertificate { get; init; }

	/// <summary>Whether users created at their first SAML sign-in are active immediately (<c>activateCreatedUsers</c>).</summary>
	[JsonPropertyName("activateCreatedUsers")]
	public bool? ActivateCreatedUsers { get; init; }
}
