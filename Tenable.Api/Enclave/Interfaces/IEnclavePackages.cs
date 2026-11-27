using Refit;
using Tenable.Api.Enclave.Models;

namespace Tenable.Api.Enclave.Interfaces;

/// <summary>Software packages found in container images (<c>public/consec/api/v1/packages</c>).</summary>
public interface IEnclavePackages
{
	/// <summary>
	/// Finds packages (<c>POST public/consec/api/v1/packages/search</c>, read-only). Requires the <c>permConSecViewApp</c>
	/// permission.
	/// </summary>
	/// <param name="request">The fields, filter, sort and page.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>One page of packages.</returns>
	[Post("public/consec/api/v1/packages/search")]
	Task<SearchPage<ContainerPackage>> SearchAsync([Body] SearchRequest request, CancellationToken cancellationToken);

	/// <summary>
	/// Counts the packages a search matches (<c>POST public/consec/api/v1/packages/search/count</c>, read-only). Requires the
	/// <c>permConSecViewApp</c> permission.
	/// </summary>
	/// <param name="request">The filter.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The count.</returns>
	[Post("public/consec/api/v1/packages/search/count")]
	Task<CountResult> CountAsync([Body] SearchRequest request, CancellationToken cancellationToken);
}
