using Refit;
using Tenable.Api.IdentityExposure.Models;

namespace Tenable.Api.IdentityExposure.Interfaces;

/// <summary>The API key of the current user (<c>api/api-key</c>).</summary>
public interface IIdentityExposureApiKey
{
	/// <summary>Gets the API key of the current user (<c>GET api/api-key</c>).</summary>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The API key. It is a credential: never log it.</returns>
	/// <remarks>Requires <c>read:api-key</c>.</remarks>
	[Get("api/api-key")]
	Task<ApiKey> GetAsync(CancellationToken cancellationToken);

	/// <summary>Creates a new API key for the current user (<c>POST api/api-key</c>).</summary>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The new API key.</returns>
	/// <remarks>
	/// Requires <c>edit:api-key</c>. <b>Caution:</b> the previous key stops working at once, including the one this client
	/// authenticates with; create a new client with the returned key.
	/// </remarks>
	[Post("api/api-key")]
	Task<ApiKey> RegenerateAsync(CancellationToken cancellationToken);
}
