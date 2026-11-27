using Refit;
using Tenable.Api.Enclave.Models;

namespace Tenable.Api.Enclave.Interfaces;

/// <summary>Container Security scanners (<c>public/consec/api/v1/scanners</c>, <c>public/consec/api/v1/scanJobs</c>).</summary>
public interface IEnclaveScanners
{
	/// <summary>
	/// Finds scanners (<c>POST public/consec/api/v1/scanners/search</c>, read-only). Scanner searches take fields, sort and
	/// paging, not a filter. Requires the <c>permConSecViewApp</c> permission.
	/// </summary>
	/// <param name="request">The fields, sort and page.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>One page of scanners.</returns>
	[Post("public/consec/api/v1/scanners/search")]
	Task<SearchPage<ContainerScanner>> SearchAsync([Body] SearchRequest request, CancellationToken cancellationToken);

	/// <summary>
	/// Creates a scanner (<c>POST public/consec/api/v1/scanners</c>). Requires the <c>permConSecManageScanners</c> permission.
	/// </summary>
	/// <param name="request">The scanner.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The scanner, with the token it authenticates with.</returns>
	[Post("public/consec/api/v1/scanners")]
	Task<ContainerScanner> CreateAsync([Body] ContainerScannerCreateRequest request, CancellationToken cancellationToken);

	/// <summary>
	/// Changes a scanner, or renews its token or version (<c>PATCH public/consec/api/v1/scanners/{scanner_id}</c>). Requires
	/// the <c>permConSecManageScanners</c> permission.
	/// </summary>
	/// <param name="scannerId">The scanner ID.</param>
	/// <param name="request">The changes.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The scanner as saved.</returns>
	[Patch("public/consec/api/v1/scanners/{scannerId}")]
	Task<ContainerScanner> UpdateAsync(string scannerId, [Body] ContainerScannerUpdateRequest request, CancellationToken cancellationToken);

	/// <summary>
	/// Deletes a scanner (<c>DELETE public/consec/api/v1/scanners/{scanner_id}</c>). Requires the
	/// <c>permConSecManageScanners</c> permission.
	/// </summary>
	/// <param name="scannerId">The scanner ID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A task that completes when the scanner is deleted.</returns>
	[Delete("public/consec/api/v1/scanners/{scannerId}")]
	Task DeleteAsync(string scannerId, CancellationToken cancellationToken);

	/// <summary>
	/// Downloads a scanner's installation package (<c>GET public/consec/api/v1/scanners/{scanner_id}/download</c>). Requires
	/// the <c>permConSecManageScanners</c> permission.
	/// </summary>
	/// <remarks>
	/// Caution: for a deployment assessment scanner the download is the cluster configuration, which carries the scanner's
	/// token. Tenable does not document whether producing it renews the token; a read-only client still sends it, since it
	/// reads what the caller can already reach.
	/// </remarks>
	/// <param name="scannerId">The scanner ID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The file, which the caller reads and disposes.</returns>
	[Get("public/consec/api/v1/scanners/{scannerId}/download")]
	Task<HttpContent> DownloadAsync(string scannerId, CancellationToken cancellationToken);

	/// <summary>
	/// Lists the registry scans assigned to a scanner (<c>GET public/consec/api/v1/scanJobs/{scanner_id}</c>). Requires the
	/// <c>permConSecScheduleScan</c> permission.
	/// </summary>
	/// <param name="scannerId">The scanner ID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The scan IDs.</returns>
	[Get("public/consec/api/v1/scanJobs/{scannerId}")]
	Task<ScannerJobs> ListJobsAsync(string scannerId, CancellationToken cancellationToken);
}
