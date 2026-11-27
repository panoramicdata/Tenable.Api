using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>The SAML single sign-on settings.</summary>
public sealed class SamlConfiguration : SamlConfigurationBase
{
	/// <summary>The self-signed certificate that Tenable Identity Exposure uses for SAML authentication (<c>encryptionCertificate</c>).</summary>
	[JsonPropertyName("encryptionCertificate")]
	public string? EncryptionCertificate { get; init; }

	/// <summary>The service provider URL to configure in the identity provider (<c>serviceProviderUrl</c>).</summary>
	[JsonPropertyName("serviceProviderUrl")]
	public string? ServiceProviderUrl { get; init; }

	/// <summary>The assertion consumer service (ACS) URL to configure in the identity provider (<c>assertEndpoint</c>).</summary>
	[JsonPropertyName("assertEndpoint")]
	public string? AssertEndpoint { get; init; }

	/// <summary>The groups whose members can sign in, each with the default security profile and roles for users created at their first sign-in (<c>allowedGroups</c>).</summary>
	[JsonPropertyName("allowedGroups")]
	public IReadOnlyList<AllowedGroup> AllowedGroups { get; init; } = [];
}
