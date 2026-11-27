using Refit;

namespace Tenable.Api.IdentityExposure.Interfaces;

/// <summary>The instance's operational metrics (<c>api/metrics</c>).</summary>
public interface IIdentityExposureMetrics
{
	/// <summary>Gets the instance's metrics (<c>GET api/metrics</c>).</summary>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The metrics, as the text the instance returns.</returns>
	/// <remarks>The definition types the response only as a string, so it is returned as text without parsing.</remarks>
	[Get("api/metrics")]
	Task<string> GetAsync(CancellationToken cancellationToken);
}
