using Refit;
using Tenable.Api.Enclave.Models;

namespace Tenable.Api.Enclave.Interfaces;

/// <summary>Vulnerabilities found in container images (<c>public/consec/api/v1/vulns</c>).</summary>
public interface IEnclaveVulnerabilities
{
	/// <summary>
	/// Finds vulnerabilities (<c>POST public/consec/api/v1/vulns/search</c>, read-only). Requires the
	/// <c>permConSecViewApp</c> permission.
	/// </summary>
	/// <param name="request">The fields, filter, sort and page.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>One page of vulnerabilities.</returns>
	[Post("public/consec/api/v1/vulns/search")]
	Task<SearchPage<ContainerVulnerability>> SearchAsync([Body] SearchRequest request, CancellationToken cancellationToken);

	/// <summary>
	/// Counts the vulnerabilities a search matches (<c>POST public/consec/api/v1/vulns/search/count</c>, read-only). Requires
	/// the <c>permConSecViewApp</c> permission.
	/// </summary>
	/// <param name="request">The filter.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The count.</returns>
	[Post("public/consec/api/v1/vulns/search/count")]
	Task<CountResult> CountAsync([Body] SearchRequest request, CancellationToken cancellationToken);
}
