using Refit;
using Tenable.Api.IdentityExposure.Models;

namespace Tenable.Api.IdentityExposure.Interfaces;

/// <summary>Roles and their permissions (<c>api/roles</c>).</summary>
public interface IIdentityExposureRoles
{
	/// <summary>Lists the roles (<c>GET api/roles</c>).</summary>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The roles.</returns>
	/// <remarks>Requires <c>read:role</c>.</remarks>
	[Get("api/roles")]
	Task<IReadOnlyList<Role>> ListAsync(CancellationToken cancellationToken);

	/// <summary>Creates roles, with no permissions (<c>POST api/roles</c>).</summary>
	/// <param name="roles">The roles to create.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The created roles.</returns>
	/// <remarks>Requires <c>create:role</c>.</remarks>
	[Post("api/roles")]
	Task<IReadOnlyList<Role>> CreateAsync([Body] IReadOnlyList<RoleCreateRequest> roles, CancellationToken cancellationToken);

	/// <summary>Gets a role (<c>GET api/roles/{id}</c>).</summary>
	/// <param name="id">The role ID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The role.</returns>
	/// <remarks>Requires <c>read:role</c>.</remarks>
	[Get("api/roles/{id}")]
	Task<Role> GetAsync(int id, CancellationToken cancellationToken);

	/// <summary>Renames or redescribes a role (<c>PATCH api/roles/{id}</c>).</summary>
	/// <param name="id">The role ID.</param>
	/// <param name="request">The changes.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The updated role.</returns>
	/// <remarks>Requires <c>edit:role</c>. The Global Administrator role cannot be changed.</remarks>
	[Patch("api/roles/{id}")]
	Task<Role> UpdateAsync(int id, [Body] RoleUpdateRequest request, CancellationToken cancellationToken);

	/// <summary>Deletes a role (<c>DELETE api/roles/{id}</c>).</summary>
	/// <param name="id">The role ID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A task that completes when the role is deleted.</returns>
	/// <remarks>Requires <c>create:role</c>.</remarks>
	[Delete("api/roles/{id}")]
	Task DeleteAsync(int id, CancellationToken cancellationToken);

	/// <summary>Replaces the permissions of a role (<c>PUT api/roles/{id}/permissions</c>).</summary>
	/// <param name="id">The role ID.</param>
	/// <param name="permissions">Every permission the role is to hold.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The role with its new permissions.</returns>
	/// <remarks>Requires <c>edit:role</c>. The Global Administrator role cannot be changed.</remarks>
	[Put("api/roles/{id}/permissions")]
	Task<Role> SetPermissionsAsync(int id, [Body] IReadOnlyList<RolePermissionEntry> permissions, CancellationToken cancellationToken);

	/// <summary>Creates a role as a copy of another, with its permissions (<c>POST api/roles/from/{fromId}</c>).</summary>
	/// <param name="fromId">The ID of the role to copy.</param>
	/// <param name="request">The name of the copy.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The created role.</returns>
	/// <remarks>Requires <c>create:role</c>.</remarks>
	[Post("api/roles/from/{fromId}")]
	Task<Role> CopyAsync(int fromId, [Body] RoleCopyRequest request, CancellationToken cancellationToken);

	/// <summary>Lists the roles new users receive by default (<c>GET api/roles/user-creation-defaults</c>).</summary>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The default roles.</returns>
	/// <remarks>Requires <c>create:user</c> and <c>read:role</c>.</remarks>
	[Get("api/roles/user-creation-defaults")]
	Task<IReadOnlyList<Role>> ListUserCreationDefaultsAsync(CancellationToken cancellationToken);
}
