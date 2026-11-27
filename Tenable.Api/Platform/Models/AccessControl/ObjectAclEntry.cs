using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.AccessControl;

/// <summary>One entry of an object's access control list.</summary>
public sealed class ObjectAclEntry
{
	/// <summary>Whom the entry applies to (<c>type</c>).</summary>
	[JsonPropertyName("type")]
	public AclEntryType? Type { get; init; }

	/// <summary>The user or group ID (<c>id</c>); absent on the default entry.</summary>
	[JsonPropertyName("id")]
	public int? Id { get; init; }

	/// <summary>The UUID of the object's owner (<c>uuid</c>).</summary>
	[JsonPropertyName("uuid")]
	public string? Uuid { get; init; }

	/// <summary>The user or group name (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The user or group display name (<c>display_name</c>).</summary>
	[JsonPropertyName("display_name")]
	public string? DisplayName { get; init; }

	/// <summary>The permission value granted (<c>permissions</c>), such as 16 (Can Use) or 64 (Can Manage).</summary>
	[JsonPropertyName("permissions")]
	public int? Permissions { get; init; }

	/// <summary>The ID of the object's owner (<c>owner</c>).</summary>
	[JsonPropertyName("owner")]
	public int? Owner { get; init; }
}
