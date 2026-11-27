using Refit;
using Tenable.Api.IdentityExposure.Models;

namespace Tenable.Api.IdentityExposure.Interfaces;

/// <summary>Secure Relays (<c>api/relays</c>).</summary>
public interface IIdentityExposureRelays
{
	/// <summary>Gets the key that links a Secure Relay to the instance (<c>GET api/relays/linking-key</c>).</summary>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The linking key. It is a credential: never log it.</returns>
	/// <remarks>Requires <c>read:relay</c>.</remarks>
	[Get("api/relays/linking-key")]
	Task<RelayLinkingKey> GetLinkingKeyAsync(CancellationToken cancellationToken);
}
