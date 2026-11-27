using Refit;
using Tenable.Api.IdentityExposure.Models;

namespace Tenable.Api.IdentityExposure.Interfaces;

/// <summary>The forests, domains and trusts a security profile sees (<c>api/profiles/{profileId}/topology</c>).</summary>
public interface IIdentityExposureTopology
{
	/// <summary>Gets the topology of a security profile (<c>GET api/profiles/{profileId}/topology</c>).</summary>
	/// <param name="profileId">The security profile ID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The forests, domains and trust relationships.</returns>
	/// <remarks>Requires <c>read:topology</c>.</remarks>
	[Get("api/profiles/{profileId}/topology")]
	Task<Topology> GetAsync(int profileId, CancellationToken cancellationToken);
}
