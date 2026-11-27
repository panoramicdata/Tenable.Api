using Refit;
using Tenable.Api.IdentityExposure.Models;

namespace Tenable.Api.IdentityExposure.Interfaces;

/// <summary>The details sent to Tenable Cloud with usage statistics (<c>api/cloud-statistics</c>).</summary>
public interface IIdentityExposureCloudStatistics
{
	/// <summary>Gets the instance and current user details sent with usage statistics (<c>GET api/cloud-statistics</c>).</summary>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The details.</returns>
	/// <remarks>Requires the <c>ioe</c> license.</remarks>
	[Get("api/cloud-statistics")]
	Task<CloudStatistics> GetAsync(CancellationToken cancellationToken);
}
