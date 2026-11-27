using Refit;
using Tenable.Api.WebAppScanning.Models;

namespace Tenable.Api.WebAppScanning.Interfaces;

/// <summary>
/// Web App Scanning vulnerabilities and their attachments (<c>was/v2/vulnerabilities/...</c>, <c>was/v2/attachments/...</c>).
/// </summary>
public interface IWasVulnerabilities
{
	/// <summary>Searches the vulnerabilities found by Web App Scanning scans (<c>POST was/v2/vulnerabilities/search</c>, read-only).</summary>
	/// <param name="options">Paging and sorting; <see langword="null"/> for Tenable's defaults.</param>
	/// <param name="filter">The filter; an empty <see cref="WasFilter"/> matches every vulnerability.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A page of vulnerabilities.</returns>
	[Post("was/v2/vulnerabilities/search")]
	Task<WasPage<WasVulnerability>> SearchAsync([Query] WasPageOptions? options, [Body] WasFilter filter, CancellationToken cancellationToken);

	/// <summary>Gets a vulnerability (<c>GET was/v2/vulnerabilities/{vuln_id}</c>).</summary>
	/// <param name="vulnId">The vulnerability UUID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The vulnerability.</returns>
	[Get("was/v2/vulnerabilities/{vulnId}")]
	Task<WasVulnerability> GetAsync(Guid vulnId, CancellationToken cancellationToken);

	/// <summary>Downloads a file attached to a vulnerability, as text or a PNG image (<c>GET was/v2/attachments/{attachment_id}</c>).</summary>
	/// <param name="attachmentId">The attachment UUID, from a vulnerability's attachments.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The file; the caller reads and disposes it.</returns>
	[Get("was/v2/attachments/{attachmentId}")]
	Task<HttpContent> DownloadAttachmentAsync(Guid attachmentId, CancellationToken cancellationToken);
}
