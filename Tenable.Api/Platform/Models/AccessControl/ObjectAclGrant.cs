using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.AccessControl;

/// <summary>One entry of an access control list to apply.</summary>
public sealed class ObjectAclGrant
{
	/// <summary>Whom the entry applies to (<c>type</c>).</summary>
	[JsonPropertyName("type")]
	public required AclEntryType Type { get; init; }

	/// <summary>The user or group ID (<c>id</c>); required for <see cref="AclEntryType.User"/> and <see cref="AclEntryType.Group"/>.</summary>
	[JsonPropertyName("id")]
	public int? Id { get; init; }

	/// <summary>The permission value to grant (<c>permissions</c>), such as 0 (none), 16 (Can Use) or 64 (Can Manage).</summary>
	[JsonPropertyName("permissions")]
	public required int Permissions { get; init; }
}
