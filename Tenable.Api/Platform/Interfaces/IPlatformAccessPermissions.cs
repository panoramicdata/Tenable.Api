using Refit;
using Tenable.Api.Platform.Models.AccessControl;

namespace Tenable.Api.Platform.Interfaces;

/// <summary>
/// Permissions: actions granted to users and groups on tags and assets (<c>api/v3/access-control/permissions</c>).
/// </summary>
/// <remarks>
/// Every operation but <see cref="ListForCurrentUserAsync"/> requires the Administrator [64] user role or the matching
/// <c>PS.ACCT_MGMT.AM_ACCESS_CONTROL</c> privilege.
/// </remarks>
public interface IPlatformAccessPermissions
{
	/// <summary>Lists the permissions of the container (<c>GET api/v3/access-control/permissions</c>).</summary>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The permissions.</returns>
	[Get("api/v3/access-control/permissions")]
	Task<AccessPermissionList> ListAsync(CancellationToken cancellationToken);

	/// <summary>Creates a permission (<c>POST api/v3/access-control/permissions</c>).</summary>
	/// <param name="request">The permission.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The created permission.</returns>
	[Post("api/v3/access-control/permissions")]
	Task<AccessPermissionDetails> CreateAsync([Body] AccessPermissionRequest request, CancellationToken cancellationToken);

	/// <summary>Gets a permission (<c>GET api/v3/access-control/permissions/{permission_uuid}</c>).</summary>
	/// <param name="permissionUuid">The permission UUID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The permission.</returns>
	[Get("api/v3/access-control/permissions/{permissionUuid}")]
	Task<AccessPermissionDetails> GetAsync(string permissionUuid, CancellationToken cancellationToken);

	/// <summary>Replaces a permission with the one given (<c>PUT api/v3/access-control/permissions/{permission_uuid}</c>).</summary>
	/// <param name="permissionUuid">The permission UUID.</param>
	/// <param name="request">The whole permission: every field is overwritten, not only those that change.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A task that completes when the permission is saved.</returns>
	[Put("api/v3/access-control/permissions/{permissionUuid}")]
	Task UpdateAsync(string permissionUuid, [Body] AccessPermissionRequest request, CancellationToken cancellationToken);

	/// <summary>Deletes a permission (<c>DELETE api/v3/access-control/permissions/{permission_uuid}</c>).</summary>
	/// <param name="permissionUuid">The permission UUID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A task that completes when the permission is deleted.</returns>
	[Delete("api/v3/access-control/permissions/{permissionUuid}")]
	Task DeleteAsync(string permissionUuid, CancellationToken cancellationToken);

	/// <summary>
	/// Lists the permissions granted to a user group, and those not granted to it
	/// (<c>GET api/v3/access-control/permissions/user-groups/{user_group_uuid}</c>).
	/// </summary>
	/// <param name="userGroupUuid">The group UUID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The granted and available permissions.</returns>
	[Get("api/v3/access-control/permissions/user-groups/{userGroupUuid}")]
	Task<AccessPermissionAssignments> ListForUserGroupAsync(string userGroupUuid, CancellationToken cancellationToken);

	/// <summary>
	/// Lists the permissions granted to a user, and those not granted to them
	/// (<c>GET api/v3/access-control/permissions/users/{user_uuid}</c>).
	/// </summary>
	/// <param name="userUuid">The user UUID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The granted and available permissions.</returns>
	[Get("api/v3/access-control/permissions/users/{userUuid}")]
	Task<AccessPermissionAssignments> ListForUserAsync(string userUuid, CancellationToken cancellationToken);

	/// <summary>Lists the permissions granted to the current user (<c>GET api/v3/access-control/permissions/users/me</c>).</summary>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>
	/// The granted permissions, with subjects limited to the current user and their groups; the available list is always empty.
	/// </returns>
	/// <remarks>Requires the Basic [16] user role or the <c>PS.ACCT_MGMT.MY_ACCOUNT.READ</c> privilege.</remarks>
	[Get("api/v3/access-control/permissions/users/me")]
	Task<AccessPermissionAssignments> ListForCurrentUserAsync(CancellationToken cancellationToken);
}
