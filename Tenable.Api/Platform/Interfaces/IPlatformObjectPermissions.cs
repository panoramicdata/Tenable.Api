using Refit;
using Tenable.Api.Platform.Models.AccessControl;

namespace Tenable.Api.Platform.Interfaces;

/// <summary>The access control lists of agent groups, policies, scans, scanners and scanner groups (<c>permissions/...</c>).</summary>
public interface IPlatformObjectPermissions
{
	/// <summary>Gets an object's access control list (<c>GET permissions/{object_type}/{object_id}</c>).</summary>
	/// <param name="objectType">The kind of object.</param>
	/// <param name="objectId">The object ID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The access control list.</returns>
	/// <remarks>
	/// Requires the Basic [16] user role, or the read privilege for the object type (such as
	/// <c>VM.VM_SENSOR.AGENT_GROUP.READ</c> for an agent group).
	/// </remarks>
	[Get("permissions/{objectType}/{objectId}")]
	Task<ObjectAcl> GetAsync(AclObjectType objectType, int objectId, CancellationToken cancellationToken);

	/// <summary>Replaces an object's access control list (<c>PUT permissions/{object_type}/{object_id}</c>).</summary>
	/// <param name="objectType">The kind of object.</param>
	/// <param name="objectId">The object ID.</param>
	/// <param name="request">The entries to apply.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A task that completes when the list is saved.</returns>
	/// <remarks>
	/// Requires the Basic [16] user role, or the edit privilege for the object type (such as
	/// <c>VM.VM_SENSOR.AGENT_GROUP.EDIT</c> for an agent group). Changes who can use or manage the object.
	/// </remarks>
	[Put("permissions/{objectType}/{objectId}")]
	Task UpdateAsync(AclObjectType objectType, int objectId, [Body] ObjectAclRequest request, CancellationToken cancellationToken);
}
