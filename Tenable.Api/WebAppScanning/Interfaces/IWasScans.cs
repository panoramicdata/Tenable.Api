using Refit;
using Tenable.Api.WebAppScanning.Models;

namespace Tenable.Api.WebAppScanning.Interfaces;

/// <summary>Web App Scanning scans, their notes, vulnerabilities and reports, and scan imports (<c>was/v2/scans/...</c>).</summary>
public interface IWasScans
{
	/// <summary>Launches a scan with a scan configuration (<c>POST was/v2/configs/{config_id}/scans</c>).</summary>
	/// <remarks>Needs the Scan Operator [24] role or the <c>WAS.SCAN_WAS.MANAGE</c> privilege.</remarks>
	/// <param name="configId">The configuration UUID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The UUID of the scan.</returns>
	[Post("was/v2/configs/{configId}/scans")]
	Task<WasScanLaunched> LaunchAsync(Guid configId, CancellationToken cancellationToken);

	/// <summary>Searches the scans of a scan configuration (<c>POST was/v2/configs/{config_id}/scans/search</c>, read-only).</summary>
	/// <param name="configId">The configuration UUID.</param>
	/// <param name="options">Paging and sorting; <see langword="null"/> for Tenable's defaults.</param>
	/// <param name="filter">The filter; an empty <see cref="WasFilter"/> matches every scan.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A page of scans.</returns>
	[Post("was/v2/configs/{configId}/scans/search")]
	Task<WasPage<WasScan>> SearchAsync(Guid configId, [Query] WasPageOptions? options, [Body] WasFilter filter, CancellationToken cancellationToken);

	/// <summary>Gets a scan (<c>GET was/v2/scans/{scan_id}</c>).</summary>
	/// <param name="scanId">The scan UUID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The scan.</returns>
	[Get("was/v2/scans/{scanId}")]
	Task<WasScan> GetAsync(Guid scanId, CancellationToken cancellationToken);

	/// <summary>Pauses, resumes or stops a scan (<c>PATCH was/v2/scans/{scan_id}</c>).</summary>
	/// <param name="scanId">The scan UUID.</param>
	/// <param name="request">The action, which must be valid for the scan's status.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A task that completes when Tenable has accepted the action.</returns>
	[Patch("was/v2/scans/{scanId}")]
	Task UpdateStatusAsync(Guid scanId, [Body] WasScanActionRequest request, CancellationToken cancellationToken);

	/// <summary>Deletes a scan and the vulnerabilities it found, in an asynchronous job (<c>DELETE was/v2/scans/{scan_id}</c>).</summary>
	/// <param name="scanId">The scan UUID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A task that completes when Tenable has accepted the deletion.</returns>
	[Delete("was/v2/scans/{scanId}")]
	Task DeleteAsync(Guid scanId, CancellationToken cancellationToken);

	/// <summary>Lists the notes of a scan (<c>GET was/v2/scans/{scan_id}/notes</c>).</summary>
	/// <param name="scanId">The scan UUID.</param>
	/// <param name="options">Paging and sorting; <see langword="null"/> for Tenable's defaults.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A page of notes.</returns>
	[Get("was/v2/scans/{scanId}/notes")]
	Task<WasPage<WasScanNote>> ListNotesAsync(Guid scanId, [Query] WasPageOptions? options, CancellationToken cancellationToken);

	/// <summary>Searches the vulnerabilities a scan found (<c>POST was/v2/scans/{scan_id}/vulnerabilities/search</c>, read-only).</summary>
	/// <param name="scanId">The scan UUID.</param>
	/// <param name="options">Paging and sorting; <see langword="null"/> for Tenable's defaults.</param>
	/// <param name="filter">The filter; an empty <see cref="WasFilter"/> matches every vulnerability.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A page of vulnerabilities.</returns>
	[Post("was/v2/scans/{scanId}/vulnerabilities/search")]
	Task<WasPage<WasVulnerability>> SearchVulnerabilitiesAsync(Guid scanId, [Query] WasPageOptions? options, [Body] WasFilter filter, CancellationToken cancellationToken);

	/// <summary>Generates a report of a scan (<c>PUT was/v2/scans/{scan_id}/report</c>); download it with <see cref="DownloadReportAsync"/>.</summary>
	/// <remarks>
	/// Generating a report changes nothing in the scan, but it is a <c>PUT</c>, so a read-only client refuses it.
	/// </remarks>
	/// <param name="scanId">The scan UUID.</param>
	/// <param name="format">The report format, such as <see cref="WasReportFormat.Pdf"/>, sent as the <c>Content-Type</c> of an empty body.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A task that completes when Tenable has accepted the request.</returns>
	[Put("was/v2/scans/{scanId}/report")]
	Task GenerateReportAsync(Guid scanId, [Body] WasReportFormat format, CancellationToken cancellationToken);

	/// <summary>
	/// Downloads a generated scan report (<c>GET was/v2/scans/{scan_id}/report</c>). Tenable answers 404 Not Found until the
	/// report is ready.
	/// </summary>
	/// <param name="scanId">The scan UUID.</param>
	/// <param name="format">The report format, such as <see cref="WasReportFormat.Pdf"/>, sent as the <c>Content-Type</c> of an empty body.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The report; the caller reads and disposes it.</returns>
	[Get("was/v2/scans/{scanId}/report")]
	Task<HttpContent> DownloadReportAsync(Guid scanId, [Body] WasReportFormat format, CancellationToken cancellationToken);

	/// <summary>Downloads the debug information of a scan, as a ZIP file (<c>GET api/v3/export/{scan_id}</c>).</summary>
	/// <param name="scanId">The scan UUID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The file; the caller reads and disposes it.</returns>
	[Get("api/v3/export/{scanId}")]
	Task<HttpContent> DownloadDebugInfoAsync(Guid scanId, CancellationToken cancellationToken);

	/// <summary>Imports a scan previously exported as JSON (<c>POST api/v3/was/import</c>, multipart).</summary>
	/// <param name="request">The scan file.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A task that completes when Tenable has accepted the import.</returns>
	[Post("api/v3/was/import")]
	Task ImportAsync([Body] WasScanImportRequest request, CancellationToken cancellationToken);
}
