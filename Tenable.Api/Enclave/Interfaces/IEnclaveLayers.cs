using Refit;
using Tenable.Api.Enclave.Models;

namespace Tenable.Api.Enclave.Interfaces;

/// <summary>Container Security image layers (<c>public/consec/api/v1/layers</c>).</summary>
public interface IEnclaveLayers
{
	/// <summary>
	/// Finds layers (<c>POST public/consec/api/v1/layers/search</c>, read-only). Requires the <c>permConSecViewApp</c>
	/// permission.
	/// </summary>
	/// <param name="request">The fields, filter, sort and page.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>One page of layers.</returns>
	[Post("public/consec/api/v1/layers/search")]
	Task<SearchPage<ContainerLayer>> SearchAsync([Body] SearchRequest request, CancellationToken cancellationToken);

	/// <summary>
	/// Counts the layers a search matches (<c>POST public/consec/api/v1/layers/search/count</c>, read-only). Requires the
	/// <c>permConSecViewApp</c> permission.
	/// </summary>
	/// <param name="request">The filter.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The count.</returns>
	[Post("public/consec/api/v1/layers/search/count")]
	Task<CountResult> CountAsync([Body] SearchRequest request, CancellationToken cancellationToken);
}
