using Refit;
using Tenable.Api.ExposureManagement.Models;

namespace Tenable.Api.ExposureManagement.Interfaces;

/// <summary>
/// Exports of inventory assets and findings (<c>api/v1/t1/inventory/export/...</c>). In beta: the responses may change.
/// Requesting an export only reads, so a read-only client may send it.
/// </summary>
/// <remarks>
/// Needs the Basic [16] role or the <c>EXPOSURE_MANAGEMENT.INVENTORY.INVENTORY.EXPORT</c> privilege. Request an export,
/// poll <see cref="GetStatusAsync"/> until it is <c>FINISHED</c>, then download each available chunk.
/// </remarks>
public interface IExposureInventoryExports
{
	/// <summary>Requests an export of the assets (<c>POST api/v1/t1/inventory/export/assets</c>).</summary>
	/// <param name="options">Properties, format, chunk size, sorting and compression; <see langword="null"/> for Tenable's defaults.</param>
	/// <param name="request">The query and filters; an empty request exports every asset.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The ID of the export.</returns>
	[Post("api/v1/t1/inventory/export/assets")]
	Task<ExportCreated> ExportAssetsAsync([Query] InventoryExportOptions? options, [Body] InventorySearchRequest request, CancellationToken cancellationToken);

	/// <summary>Requests an export of the findings (<c>POST api/v1/t1/inventory/export/findings</c>).</summary>
	/// <param name="options">Properties, format, chunk size, sorting and compression; <see langword="null"/> for Tenable's defaults.</param>
	/// <param name="request">The query and filters; an empty request exports every finding.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The ID of the export.</returns>
	[Post("api/v1/t1/inventory/export/findings")]
	Task<ExportCreated> ExportFindingsAsync([Query] InventoryExportOptions? options, [Body] InventorySearchRequest request, CancellationToken cancellationToken);

	/// <summary>Lists up to 1,000 asset export jobs of the last 3 days (<c>GET api/v1/t1/inventory/export/assets/status</c>).</summary>
	/// <param name="options">Status filter and limit; <see langword="null"/> for every job.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The jobs.</returns>
	[Get("api/v1/t1/inventory/export/assets/status")]
	Task<InventoryExportJobList> ListAssetExportsAsync([Query] InventoryExportJobOptions? options, CancellationToken cancellationToken);

	/// <summary>Lists up to 1,000 finding export jobs of the last 3 days (<c>GET api/v1/t1/inventory/export/findings/status</c>).</summary>
	/// <param name="options">Status filter and limit; <see langword="null"/> for every job.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The jobs.</returns>
	[Get("api/v1/t1/inventory/export/findings/status")]
	Task<InventoryExportJobList> ListFindingExportsAsync([Query] InventoryExportJobOptions? options, CancellationToken cancellationToken);

	/// <summary>Gets the status of an export and its available chunks (<c>GET api/v1/t1/inventory/export/{export_id}/status</c>).</summary>
	/// <param name="exportId">The export UUID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The status.</returns>
	[Get("api/v1/t1/inventory/export/{exportId}/status")]
	Task<InventoryExportStatus> GetStatusAsync(Guid exportId, CancellationToken cancellationToken);

	/// <summary>Downloads one chunk of an export (<c>GET api/v1/t1/inventory/export/{export_id}/download/{chunk_id}</c>).</summary>
	/// <remarks>Tenable answers 204 No Content, an empty body, while the chunk is not ready. Each CSV chunk has its own header row.</remarks>
	/// <param name="exportId">The export UUID.</param>
	/// <param name="chunkId">The chunk number.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The JSON or CSV chunk, GZIP-compressed if requested; the caller reads and disposes it.</returns>
	[Get("api/v1/t1/inventory/export/{exportId}/download/{chunkId}")]
	Task<HttpContent> DownloadChunkAsync(Guid exportId, int chunkId, CancellationToken cancellationToken);
}
