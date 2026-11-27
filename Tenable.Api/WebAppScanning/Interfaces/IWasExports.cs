using Refit;
using Tenable.Api.WebAppScanning.Models;

namespace Tenable.Api.WebAppScanning.Interfaces;

/// <summary>
/// Exports of Web App Scanning findings (<c>was/v1/export/vulns/...</c>). Requesting an export only reads, so a read-only
/// client may send it; cancelling one is refused.
/// </summary>
/// <remarks>
/// Request an export, poll <see cref="GetStatusAsync"/> and download each available chunk within 24 hours. Chunks are
/// processed in parallel and may finish out of order.
/// </remarks>
public interface IWasExports
{
	/// <summary>Requests an export of findings (<c>POST was/v1/export/vulns</c>).</summary>
	/// <param name="request">The chunk size, properties and filters.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The UUID of the export.</returns>
	[Post("was/v1/export/vulns")]
	Task<WasExportCreated> ExportFindingsAsync([Body] WasFindingsExportRequest request, CancellationToken cancellationToken);

	/// <summary>Lists the 1,000 most recent findings export jobs (<c>GET was/v1/export/vulns/status</c>).</summary>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The jobs.</returns>
	[Get("was/v1/export/vulns/status")]
	Task<WasExportJobList> ListAsync(CancellationToken cancellationToken);

	/// <summary>Gets the status of a findings export and its chunks (<c>GET was/v1/export/vulns/{export_uuid}/status</c>).</summary>
	/// <param name="exportUuid">The export UUID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The status.</returns>
	[Get("was/v1/export/vulns/{exportUuid}/status")]
	Task<WasExportStatus> GetStatusAsync(string exportUuid, CancellationToken cancellationToken);

	/// <summary>Downloads one chunk of findings, a JSON array (<c>GET was/v1/export/vulns/{export_uuid}/chunks/{chunk_id}</c>).</summary>
	/// <param name="exportUuid">The export UUID.</param>
	/// <param name="chunkId">The chunk ID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The chunk; the caller reads and disposes it.</returns>
	[Get("was/v1/export/vulns/{exportUuid}/chunks/{chunkId}")]
	Task<HttpContent> DownloadChunkAsync(string exportUuid, int chunkId, CancellationToken cancellationToken);

	/// <summary>
	/// Cancels a findings export (<c>POST was/v1/export/vulns/{export_uuid}/cancel</c>). The chunk being processed is
	/// finished; finished chunks stay available.
	/// </summary>
	/// <param name="exportUuid">The export UUID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The job status.</returns>
	[Post("was/v1/export/vulns/{exportUuid}/cancel")]
	Task<WasExportCancellation> CancelAsync(string exportUuid, CancellationToken cancellationToken);
}
