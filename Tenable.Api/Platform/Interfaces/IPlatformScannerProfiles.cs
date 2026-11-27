using Refit;
using Tenable.Api.Platform.Models.Scanners;

namespace Tenable.Api.Platform.Interfaces;

/// <summary>
/// Assigning scanners to scanner profiles in bulk (<c>scanners/scanners/bulkAssignToProfile</c>,
/// <c>scanners/request-status</c>). Use <see cref="IPlatformSensorProfiles"/> to manage the profiles themselves.
/// </summary>
public interface IPlatformScannerProfiles
{
	/// <summary>
	/// Gets the progress of a bulk scanner change (<c>GET scanners/request-status/{request_status_id}</c>). Requires the Scan
	/// Manager [40] role or a <c>VM.VM_SENSOR.*.READ</c> privilege.
	/// </summary>
	/// <param name="requestStatusId">The ID a bulk change returned.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The status.</returns>
	[Get("scanners/request-status/{requestStatusId}")]
	Task<ScannerRequestStatus> GetRequestStatusAsync(Guid requestStatusId, CancellationToken cancellationToken);

	/// <summary>
	/// Assigns scanners to a scanner profile, in the background (<c>POST scanners/scanners/bulkAssignToProfile</c>). Requires
	/// the Scan Manager [40] role or the <c>VM.VM_SENSOR.VM_SCANNER.EDIT</c> privilege.
	/// </summary>
	/// <param name="request">The profile and scanners.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The ID to follow the change by.</returns>
	[Post("scanners/scanners/bulkAssignToProfile")]
	Task<BulkRequestAccepted> AssignAsync([Body] ScannerProfileAssignmentRequest request, CancellationToken cancellationToken);

	/// <summary>
	/// Removes scanners from a scanner profile, returning them to the default profile, in the background
	/// (<c>DELETE scanners/scanners/bulkAssignToProfile</c>, with a body). Requires the Scan Manager [40] role or the
	/// <c>VM.VM_SENSOR.VM_SCANNER.EDIT</c> privilege.
	/// </summary>
	/// <param name="request">The profile and scanners.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The ID to follow the change by.</returns>
	[Delete("scanners/scanners/bulkAssignToProfile")]
	Task<BulkRequestAccepted> UnassignAsync([Body] ScannerProfileAssignmentRequest request, CancellationToken cancellationToken);
}
