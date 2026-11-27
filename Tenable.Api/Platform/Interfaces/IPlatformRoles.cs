using Refit;
using Tenable.Api.Platform.Models.AccessControl;

namespace Tenable.Api.Platform.Interfaces;

/// <summary>Standard and custom roles, and the privileges a role can grant (<c>access-control/v1/roles</c>).</summary>
/// <remarks>Every operation requires the Administrator [64] user role or the matching <c>PS.ACCT_MGMT.AM_ACCESS_CONTROL</c> privilege.</remarks>
public interface IPlatformRoles
{
	/// <summary>Lists every privilege a custom role can grant, and how they relate (<c>GET access-control/v1/role-permissions</c>).</summary>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The privileges.</returns>
	[Get("access-control/v1/role-permissions")]
	Task<IReadOnlyList<RolePrivilege>> ListPermissionsAsync(CancellationToken cancellationToken);

	/// <summary>Lists the standard and custom roles (<c>GET access-control/v1/roles</c>).</summary>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The roles.</returns>
	[Get("access-control/v1/roles")]
	Task<IReadOnlyList<Role>> ListAsync(CancellationToken cancellationToken);

	/// <summary>Creates a custom role (<c>POST access-control/v1/roles</c>).</summary>
	/// <param name="request">The role.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The created role.</returns>
	[Post("access-control/v1/roles")]
	Task<Role> CreateAsync([Body] RoleCreateRequest request, CancellationToken cancellationToken);

	/// <summary>Gets a role (<c>GET access-control/v1/roles/{role_uuid}</c>).</summary>
	/// <param name="roleUuid">The role UUID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The role.</returns>
	[Get("access-control/v1/roles/{roleUuid}")]
	Task<Role> GetAsync(string roleUuid, CancellationToken cancellationToken);

	/// <summary>Updates a custom role (<c>PUT access-control/v1/roles/{role_uuid}</c>).</summary>
	/// <param name="roleUuid">The role UUID.</param>
	/// <param name="request">The new values.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The updated role.</returns>
	[Put("access-control/v1/roles/{roleUuid}")]
	Task<Role> UpdateAsync(string roleUuid, [Body] RoleUpdateRequest request, CancellationToken cancellationToken);

	/// <summary>Deletes a custom role (<c>DELETE access-control/v1/roles/{role_uuid}</c>).</summary>
	/// <param name="roleUuid">The role UUID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A task that completes when the role is deleted.</returns>
	[Delete("access-control/v1/roles/{roleUuid}")]
	Task DeleteAsync(string roleUuid, CancellationToken cancellationToken);
}
