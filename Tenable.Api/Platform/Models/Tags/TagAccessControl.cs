using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Tags;

/// <summary>
/// Who may use and change a tag value. Permissions are <c>ALL</c>, <c>CAN_EDIT</c> and <c>CAN_SET_PERMISSIONS</c>.
/// </summary>
public sealed class TagAccessControl
{
	/// <summary>The current user's permissions (<c>current_user_permissions</c>).</summary>
	[JsonPropertyName("current_user_permissions")]
	public IReadOnlyList<string>? CurrentUserPermissions { get; init; }

	/// <summary>The permissions that can be granted (<c>defined_domain_permissions</c>).</summary>
	[JsonPropertyName("defined_domain_permissions")]
	public IReadOnlyList<string>? DefinedDomainPermissions { get; init; }

	/// <summary>The permissions every user has (<c>all_users_permissions</c>).</summary>
	[JsonPropertyName("all_users_permissions")]
	public IReadOnlyList<string>? AllUsersPermissions { get; init; }

	/// <summary>The permissions granted to users, groups and roles (<c>current_domain_permissions</c>).</summary>
	[JsonPropertyName("current_domain_permissions")]
	public IReadOnlyList<TagPermissionGrant>? CurrentDomainPermissions { get; init; }

	/// <summary>The version of these settings (<c>version</c>).</summary>
	[JsonPropertyName("version")]
	public long? Version { get; init; }
}
