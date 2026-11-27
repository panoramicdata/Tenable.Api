using Refit;
using Tenable.Api.ExposureManagement.Models;

namespace Tenable.Api.ExposureManagement.Interfaces;

/// <summary>
/// Exports of the top attack paths, the attack techniques and the MITRE ATT&amp;CK heatmap (<c>api/v1/export/...</c>).
/// Requesting an export only reads, so a read-only client may send it.
/// </summary>
/// <remarks>
/// Every operation needs the Basic [16] role or the <c>EXPOSURE_MANAGEMENT.ATTACK_PATH.ATTACK_PATH.WRITE</c> privilege.
/// Request an export, poll <see cref="GetStatusAsync"/> until it is <c>FINISHED</c>, then <see cref="DownloadAsync"/>.
/// </remarks>
public interface IExposureAttackPathExports
{
	/// <summary>Requests an export of the top attack paths (<c>POST api/v1/export/attack-path</c>).</summary>
	/// <param name="request">The format, filters, columns and sort order.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The ID of the export.</returns>
	[Post("api/v1/export/attack-path")]
	Task<ExportCreated> ExportPathsAsync([Body] AttackPathExportRequest request, CancellationToken cancellationToken);

	/// <summary>Requests an export of the attack techniques (<c>POST api/v1/export/attack-technique</c>).</summary>
	/// <param name="request">The format, filters, columns and sort order.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The ID of the export.</returns>
	[Post("api/v1/export/attack-technique")]
	Task<ExportCreated> ExportTechniquesAsync([Body] AttackTechniqueExportRequest request, CancellationToken cancellationToken);

	/// <summary>
	/// Requests an export of the MITRE ATT&amp;CK heatmap (<c>POST api/v1/export/mitre-heatmap</c>). A JSON export is a
	/// MITRE ATT&amp;CK Navigator layer; a CSV export is a flat table of techniques.
	/// </summary>
	/// <param name="request">The format, filter and columns.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The ID of the export.</returns>
	[Post("api/v1/export/mitre-heatmap")]
	Task<ExportCreated> ExportMitreHeatmapAsync([Body] MitreHeatmapExportRequest request, CancellationToken cancellationToken);

	/// <summary>Gets the status of an export (<c>GET api/v1/export/{export_id}/status</c>).</summary>
	/// <param name="exportId">The export UUID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The status.</returns>
	[Get("api/v1/export/{exportId}/status")]
	Task<AttackPathExportStatus> GetStatusAsync(Guid exportId, CancellationToken cancellationToken);

	/// <summary>
	/// Downloads a finished export, in the format it was requested in (<c>GET api/v1/export/{export_id}/download</c>).
	/// </summary>
	/// <remarks>Tenable answers 204 No Content, an empty body, while the export is not ready.</remarks>
	/// <param name="exportId">The export UUID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The CSV or JSON content; the caller reads and disposes it.</returns>
	[Get("api/v1/export/{exportId}/download")]
	Task<HttpContent> DownloadAsync(Guid exportId, CancellationToken cancellationToken);
}
