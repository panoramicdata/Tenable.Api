using Refit;
using Tenable.Api.WebAppScanning.Models;

namespace Tenable.Api.WebAppScanning.Interfaces;

/// <summary>Web application assets (<c>api/v2/was/applications</c>).</summary>
public interface IWasApplications
{
	/// <summary>
	/// Adds web application assets, each defined by a URL of protocol, host, port and path (<c>POST api/v2/was/applications</c>).
	/// </summary>
	/// <param name="applications">The applications, sent as a JSON array.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A task that completes when Tenable has added the applications.</returns>
	[Post("api/v2/was/applications")]
	Task AddAsync([Body] IReadOnlyList<WasApplicationRequest> applications, CancellationToken cancellationToken);
}
