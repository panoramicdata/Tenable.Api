using Refit;
using Tenable.Api.Platform.Models.AccessControl;

namespace Tenable.Api.Platform.Interfaces;

/// <summary>User groups and their members (<c>groups</c>).</summary>
public interface IPlatformUserGroups
{
	/// <summary>Lists the user groups of the container (<c>GET groups</c>).</summary>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The groups.</returns>
	/// <remarks>Requires the Basic [16] user role or the <c>PS.ACCT_MGMT.AM_ACCESS_CONTROL.READ</c> privilege.</remarks>
	[Get("groups")]
	Task<UserGroupList> ListAsync(CancellationToken cancellationToken);

	/// <summary>Creates a user group (<c>POST groups</c>).</summary>
	/// <param name="request">The group.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The created group.</returns>
	/// <remarks>Requires the Administrator [64] user role or the <c>PS.ACCT_MGMT.AM_ACCESS_CONTROL.CREATE</c> privilege.</remarks>
	[Post("groups")]
	Task<UserGroup> CreateAsync([Body] UserGroupRequest request, CancellationToken cancellationToken);

	/// <summary>Renames a user group or changes its SAML setting (<c>PUT groups/{group_uuid}</c>).</summary>
	/// <param name="groupId">The group UUID or ID.</param>
	/// <param name="request">The new values.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The updated group.</returns>
	/// <remarks>Requires the Administrator [64] user role or the <c>PS.ACCT_MGMT.AM_ACCESS_CONTROL.EDIT</c> privilege.</remarks>
	[Put("groups/{groupId}")]
	Task<UserGroup> UpdateAsync(string groupId, [Body] UserGroupRequest request, CancellationToken cancellationToken);

	/// <summary>Deletes a user group, which must have no users (<c>DELETE groups/{group_uuid}</c>).</summary>
	/// <param name="groupId">The group UUID or ID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A task that completes when the group is deleted.</returns>
	/// <remarks>Requires the Administrator [64] user role or the <c>PS.ACCT_MGMT.AM_ACCESS_CONTROL.DELETE</c> privilege.</remarks>
	[Delete("groups/{groupId}")]
	Task DeleteAsync(string groupId, CancellationToken cancellationToken);

	/// <summary>Lists the users in a group (<c>GET groups/{group_uuid}/users</c>).</summary>
	/// <param name="groupId">The group UUID or ID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The group's users.</returns>
	/// <remarks>Requires the Administrator [64] user role or the <c>PS.ACCT_MGMT.AM_ACCESS_CONTROL.READ</c> privilege.</remarks>
	[Get("groups/{groupId}/users")]
	Task<UserList> ListUsersAsync(string groupId, CancellationToken cancellationToken);

	/// <summary>Adds a user to a group (<c>POST groups/{group_uuid}/users/{user_uuid}</c>).</summary>
	/// <param name="groupId">The group UUID or ID.</param>
	/// <param name="userId">The user UUID or ID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A task that completes when the user is added.</returns>
	/// <remarks>Requires the Administrator [64] user role or the <c>PS.ACCT_MGMT.AM_ACCESS_CONTROL.EDIT</c> privilege.</remarks>
	[Post("groups/{groupId}/users/{userId}")]
	Task AddUserAsync(string groupId, string userId, CancellationToken cancellationToken);

	/// <summary>Removes a user from a group (<c>DELETE groups/{group_uuid}/users/{user_uuid}</c>).</summary>
	/// <param name="groupId">The group UUID or ID.</param>
	/// <param name="userId">The user UUID or ID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A task that completes when the user is removed.</returns>
	/// <remarks>Requires the Administrator [64] user role or the <c>PS.ACCT_MGMT.AM_ACCESS_CONTROL.EDIT</c> privilege.</remarks>
	[Delete("groups/{groupId}/users/{userId}")]
	Task RemoveUserAsync(string groupId, string userId, CancellationToken cancellationToken);
}
