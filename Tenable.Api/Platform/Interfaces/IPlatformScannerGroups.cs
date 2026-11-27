using Refit;
using Tenable.Api.Platform.Models.Scanners;

namespace Tenable.Api.Platform.Interfaces;

/// <summary>
/// Scanner groups, which spread scans across their scanners (<c>scanner-groups</c>). Requires the Scan Manager [40] role or
/// a <c>VM.VM_SENSOR.SCANNER_GROUP.*</c> privilege, except where noted.
/// </summary>
public interface IPlatformScannerGroups
{
	/// <summary>Lists the scanner groups (<c>GET scanner-groups</c>).</summary>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The groups.</returns>
	[Get("scanner-groups")]
	Task<ScannerGroupList> ListAsync(CancellationToken cancellationToken);

	/// <summary>Creates a scanner group (<c>POST scanner-groups</c>).</summary>
	/// <param name="request">The group.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The created group.</returns>
	[Post("scanner-groups")]
	Task<ScannerGroup> CreateAsync([Body] ScannerGroupCreateRequest request, CancellationToken cancellationToken);

	/// <summary>Gets a scanner group (<c>GET scanner-groups/{group_id}</c>).</summary>
	/// <param name="groupId">The group ID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The group.</returns>
	[Get("scanner-groups/{groupId}")]
	Task<ScannerGroup> GetAsync(int groupId, CancellationToken cancellationToken);

	/// <summary>Renames a scanner group (<c>PUT scanner-groups/{group_id}</c>).</summary>
	/// <param name="groupId">The group ID.</param>
	/// <param name="request">The new name.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The group as saved.</returns>
	[Put("scanner-groups/{groupId}")]
	Task<ScannerGroupUpdateResult> UpdateAsync(int groupId, [Body] ScannerGroupUpdateRequest request, CancellationToken cancellationToken);

	/// <summary>Deletes a scanner group (<c>DELETE scanner-groups/{group_id}</c>).</summary>
	/// <param name="groupId">The group ID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A task that completes when the group is deleted.</returns>
	[Delete("scanner-groups/{groupId}")]
	Task DeleteAsync(int groupId, CancellationToken cancellationToken);

	/// <summary>Lists a scanner group's scan routes (<c>GET scanner-groups/{group_id}/routes</c>).</summary>
	/// <param name="groupId">The group ID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The routes.</returns>
	[Get("scanner-groups/{groupId}/routes")]
	Task<IReadOnlyList<ScanRoute>> ListRoutesAsync(int groupId, CancellationToken cancellationToken);

	/// <summary>
	/// Replaces a scanner group's scan routes (<c>PUT scanner-groups/{group_id}/routes</c>). Also requires the Can Edit [64]
	/// scan permission.
	/// </summary>
	/// <param name="groupId">The group ID.</param>
	/// <param name="request">The routes.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A task that completes when the routes are saved.</returns>
	[Put("scanner-groups/{groupId}/routes")]
	Task UpdateRoutesAsync(int groupId, [Body] ScanRoutesRequest request, CancellationToken cancellationToken);

	/// <summary>Lists the scanners in a scanner group (<c>GET scanner-groups/{group_id}/scanners</c>).</summary>
	/// <param name="groupId">The group ID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The scanners.</returns>
	[Get("scanner-groups/{groupId}/scanners")]
	Task<ScannerList> ListScannersAsync(int groupId, CancellationToken cancellationToken);

	/// <summary>
	/// Adds a scanner to a scanner group (<c>POST scanner-groups/{group_id}/scanners/{scanner_id}</c>). Requires the Basic [16]
	/// role or a <c>VM.VM_SENSOR.*.EDIT</c> privilege.
	/// </summary>
	/// <param name="groupId">The group ID.</param>
	/// <param name="scannerId">The scanner ID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A task that completes when the scanner is added.</returns>
	[Post("scanner-groups/{groupId}/scanners/{scannerId}")]
	Task AddScannerAsync(int groupId, int scannerId, CancellationToken cancellationToken);

	/// <summary>
	/// Removes a scanner from a scanner group (<c>DELETE scanner-groups/{group_id}/scanners/{scanner_id}</c>). Requires the
	/// Basic [16] role or a <c>VM.VM_SENSOR.*.EDIT</c> privilege.
	/// </summary>
	/// <param name="groupId">The group ID.</param>
	/// <param name="scannerId">The scanner ID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A task that completes when the scanner is removed.</returns>
	[Delete("scanner-groups/{groupId}/scanners/{scannerId}")]
	Task RemoveScannerAsync(int groupId, int scannerId, CancellationToken cancellationToken);
}
