using Refit;
using Tenable.Api.Platform.Models.Scanners;

namespace Tenable.Api.Platform.Interfaces;

/// <summary>
/// Tenable Vulnerability Management scanners (<c>scanners</c>). Reads require the Scan Manager [40] role or a
/// <c>VM.VM_SENSOR.*.READ</c> privilege; changes the Scan Manager [40] role or the matching <c>EDIT</c> or <c>DELETE</c>
/// privilege.
/// </summary>
public interface IPlatformScanners
{
	/// <summary>Lists the scanners, scanner groups and cloud scanner pools (<c>GET scanners</c>).</summary>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The scanners.</returns>
	[Get("scanners")]
	Task<ScannerList> ListAsync(CancellationToken cancellationToken);

	/// <summary>Gets a scanner (<c>GET scanners/{scanner_id}</c>).</summary>
	/// <param name="scannerId">The scanner ID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The scanner, with its remote settings.</returns>
	[Get("scanners/{scannerId}")]
	Task<Scanner> GetAsync(int scannerId, CancellationToken cancellationToken);

	/// <summary>
	/// Renames a scanner, or updates its plugins or software (<c>PUT scanners/{scanner_id}</c>). Use
	/// <see cref="IPlatformNetworks"/> to move a scanner to another network.
	/// </summary>
	/// <param name="scannerId">The scanner ID.</param>
	/// <param name="request">The changes.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The scanner as saved.</returns>
	[Put("scanners/{scannerId}")]
	Task<ScannerUpdateResult> UpdateAsync(int scannerId, [Body] ScannerUpdateRequest request, CancellationToken cancellationToken);

	/// <summary>Deletes and unlinks a scanner (<c>DELETE scanners/{scanner_id}</c>).</summary>
	/// <param name="scannerId">The scanner ID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A task that completes when the scanner is deleted.</returns>
	[Delete("scanners/{scannerId}")]
	Task DeleteAsync(int scannerId, CancellationToken cancellationToken);

	/// <summary>
	/// Gets the AWS instance an AWS scanner can scan (<c>GET scanners/{scanner_id}/aws-targets</c>).
	/// </summary>
	/// <remarks>
	/// Tenable's definition documents one target object; its example (<c>{"object": "aws-target"}</c>) shows none of the
	/// target's fields. This follows the definition's schema.
	/// </remarks>
	/// <param name="scannerId">The scanner ID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The target.</returns>
	[Get("scanners/{scannerId}/aws-targets")]
	Task<AwsTarget> GetAwsTargetsAsync(int scannerId, CancellationToken cancellationToken);

	/// <summary>
	/// Gets a scanner's linking key (<c>GET scanners/{scanner_id}/key</c>). Requires the Scan Manager [40] role or the
	/// <c>VM.VM_SENSOR.LINKING_KEY.READ</c> privilege.
	/// </summary>
	/// <param name="scannerId">
	/// The scanner ID or UUID; <c>00000000-0000-0000-0000-00000000000000000000000000001</c> gets the container's linking key.
	/// </param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The key, which is a secret.</returns>
	[Get("scanners/{scannerId}/key")]
	Task<ScannerKey> GetKeyAsync(string scannerId, CancellationToken cancellationToken);

	/// <summary>Lists the scans running on a scanner (<c>GET scanners/{scanner_id}/scans</c>).</summary>
	/// <param name="scannerId">The scanner ID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The running scans.</returns>
	[Get("scanners/{scannerId}/scans")]
	Task<RunningScanList> ListScansAsync(int scannerId, CancellationToken cancellationToken);
}
