using Refit;
using Tenable.Api.IdentityExposure.Models;

namespace Tenable.Api.IdentityExposure.Interfaces;

/// <summary>The version and host name of the instance (<c>api/about</c>).</summary>
public interface IIdentityExposureAbout
{
	/// <summary>Gets the version and host name of the instance, and whether it is SaaS (<c>GET api/about</c>).</summary>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The instance details.</returns>
	/// <remarks>Needs no authentication, though the client sends its API key anyway.</remarks>
	[Get("api/about")]
	Task<AboutInfo> GetAsync(CancellationToken cancellationToken);
}
