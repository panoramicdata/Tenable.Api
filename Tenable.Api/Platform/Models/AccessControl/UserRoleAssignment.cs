using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.AccessControl;

/// <summary>The role assigned to a user (<c>access-control/v1/users/{user_uuid}/roles</c>).</summary>
public sealed class UserRoleAssignment
{
	/// <summary>The UUID of the user's container (<c>container_uuid</c>).</summary>
	[JsonPropertyName("container_uuid")]
	public string? ContainerUuid { get; init; }

	/// <summary>The user UUID (<c>user_uuid</c>).</summary>
	[JsonPropertyName("user_uuid")]
	public string? UserUuid { get; init; }

	/// <summary>The UUIDs of the user's roles (<c>role_uuids</c>); a user has one role.</summary>
	[JsonPropertyName("role_uuids")]
	public IReadOnlyList<string> RoleUuids { get; init; } = [];
}
