using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.AccessControl;

/// <summary>The role to give a user (<c>PUT access-control/v1/users/{user_uuid}/roles</c>).</summary>
public sealed class UserRoleRequest
{
	/// <summary>The role UUID, as a list of exactly one (<c>role_uuids</c>).</summary>
	[JsonPropertyName("role_uuids")]
	public required IReadOnlyList<string> RoleUuids { get; init; }
}
