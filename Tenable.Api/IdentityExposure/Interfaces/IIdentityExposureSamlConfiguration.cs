using Refit;
using Tenable.Api.IdentityExposure.Models;

namespace Tenable.Api.IdentityExposure.Interfaces;

/// <summary>The SAML single sign-on settings (<c>api/saml-configuration</c>).</summary>
public interface IIdentityExposureSamlConfiguration
{
	/// <summary>Gets the SAML single sign-on settings (<c>GET api/saml-configuration</c>).</summary>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The settings.</returns>
	/// <remarks>Requires <c>read:saml-configuration</c>.</remarks>
	[Get("api/saml-configuration")]
	Task<SamlConfiguration> GetAsync(CancellationToken cancellationToken);

	/// <summary>Changes the SAML single sign-on settings (<c>PATCH api/saml-configuration</c>).</summary>
	/// <param name="request">The changes.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The settings after the change.</returns>
	/// <remarks>Requires <c>edit:saml-configuration</c>. A wrong setting can stop SAML users signing in.</remarks>
	[Patch("api/saml-configuration")]
	Task<SamlConfiguration> UpdateAsync([Body] SamlConfigurationUpdateRequest request, CancellationToken cancellationToken);

	/// <summary>Generates a new SAML encryption certificate (<c>GET api/saml-configuration/generate-certificate</c>).</summary>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The new certificate.</returns>
	/// <remarks>
	/// Requires <c>edit:saml-configuration</c>. <b>Caution:</b> although a GET, this replaces the stored certificate, which
	/// cannot be restored; update the identity provider with the new one. A read-only client does not refuse it, because
	/// read-only mode lets every GET through.
	/// </remarks>
	[Get("api/saml-configuration/generate-certificate")]
	Task<SamlCertificate> GenerateCertificateAsync(CancellationToken cancellationToken);
}
