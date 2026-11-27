using Refit;
using Tenable.Api.Enclave.Models;

namespace Tenable.Api.Enclave.Interfaces;

/// <summary>Container Security images (<c>public/consec/api/v1/images</c>), their sources and SBOMs.</summary>
public interface IEnclaveImages
{
	/// <summary>
	/// Finds images (<c>POST public/consec/api/v1/images/search</c>, read-only). Requires the <c>permConSecViewApp</c>
	/// permission.
	/// </summary>
	/// <param name="request">The fields, filter, sort and page.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>One page of images.</returns>
	[Post("public/consec/api/v1/images/search")]
	Task<SearchPage<ContainerImage>> SearchAsync([Body] SearchRequest request, CancellationToken cancellationToken);

	/// <summary>
	/// Counts the images a search matches (<c>POST public/consec/api/v1/images/search/count</c>, read-only). Requires the
	/// <c>permConSecViewApp</c> permission.
	/// </summary>
	/// <param name="request">The filter.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The count.</returns>
	[Post("public/consec/api/v1/images/search/count")]
	Task<CountResult> CountAsync([Body] SearchRequest request, CancellationToken cancellationToken);

	/// <summary>
	/// Lists the registries, pipelines and clusters a grid's results come from (<c>GET public/consec/api/v1/source-tree</c>).
	/// Requires the <c>permConSecViewApp</c> permission.
	/// </summary>
	/// <param name="grid">The grid (<c>grid</c>).</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The sources, with counts.</returns>
	[Get("public/consec/api/v1/source-tree")]
	Task<SourceTree> GetSourceTreeAsync([AliasAs("grid")] SourceTreeGrid grid, CancellationToken cancellationToken);

	/// <summary>
	/// Lists every image tag (<c>GET public/consec/api/v1/images/tags</c>). Requires the <c>permConSecViewApp</c> permission.
	/// </summary>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The tags.</returns>
	[Get("public/consec/api/v1/images/tags")]
	Task<ImageTags> ListTagsAsync(CancellationToken cancellationToken);

	/// <summary>
	/// Deletes images and their findings (<c>POST public/consec/api/v1/images/delete</c>). Tenable accepts the request and
	/// deletes them in the background. Requires the <c>permConSecManageScanners</c> permission.
	/// </summary>
	/// <param name="request">The images' asset IDs.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>Tenable's confirmation.</returns>
	[Post("public/consec/api/v1/images/delete")]
	Task<MessageResult> DeleteAsync([Body] ImageDeleteRequest request, CancellationToken cancellationToken);

	/// <summary>
	/// Downloads a CycloneDX software bill of materials of images (<c>POST public/consec/api/v1/exports/sbom</c>, read-only).
	/// Requires the <c>permConSecManageScanners</c> permission.
	/// </summary>
	/// <param name="request">The images and format.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The file, which the caller reads and disposes.</returns>
	[Post("public/consec/api/v1/exports/sbom")]
	Task<HttpContent> DownloadSbomAsync([Body] SbomRequest request, CancellationToken cancellationToken);
}
