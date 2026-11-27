using Refit;
using Tenable.Api.Platform.Models.Scanners;

namespace Tenable.Api.Platform.Interfaces;

/// <summary>
/// Instructions for scanners: linking, scan control and directives (<c>scanners/...</c>). Each requires the Scan Manager
/// [40] role or the <c>VM.VM_SENSOR.VM_SCANNER.EDIT</c> privilege.
/// </summary>
public interface IPlatformScannerTasks
{
	/// <summary>Links or unlinks a scanner (<c>PUT scanners/{scanner_id}/link</c>).</summary>
	/// <param name="scannerId">The scanner ID.</param>
	/// <param name="request">Whether to link it.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A task that completes when the link state is changed.</returns>
	[Put("scanners/{scannerId}/link")]
	Task SetLinkStateAsync(int scannerId, [Body] ScannerLinkRequest request, CancellationToken cancellationToken);

	/// <summary>Stops, pauses or resumes a scan running on a scanner (<c>POST scanners/{scanner_id}/scans/{scan_uuid}/control</c>).</summary>
	/// <param name="scannerId">The scanner ID.</param>
	/// <param name="scanUuid">The running scan's UUID, from <see cref="IPlatformScanners.ListScansAsync"/>.</param>
	/// <param name="request">The action.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A task that completes when the action is accepted.</returns>
	[Post("scanners/{scannerId}/scans/{scanUuid}/control")]
	Task ControlScanAsync(int scannerId, string scanUuid, [Body] ScanControlRequest request, CancellationToken cancellationToken);

	/// <summary>Sends a scanner an instruction to restart or change settings (<c>POST scanners/{scanner_uuid}/directives</c>).</summary>
	/// <param name="scannerUuid">The scanner's UUID.</param>
	/// <param name="request">The directive.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The queued directive.</returns>
	[Post("scanners/{scannerUuid}/directives")]
	Task<ScannerDirectiveResult> SendDirectiveAsync(Guid scannerUuid, [Body] ScannerDirective request, CancellationToken cancellationToken);

	/// <summary>Sends several scanners, or all of them, an instruction (<c>POST scanners/bulk/directives</c>).</summary>
	/// <param name="request">The scanners and directive.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The queued directives, one per scanner.</returns>
	[Post("scanners/bulk/directives")]
	Task<IReadOnlyList<ScannerDirectiveResult>> SendBulkDirectiveAsync([Body] BulkScannerDirectiveRequest request, CancellationToken cancellationToken);
}
