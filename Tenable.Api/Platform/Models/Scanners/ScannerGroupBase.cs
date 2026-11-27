using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Scanners;

/// <summary>The fields shared by a scanner group as listed and as returned by an update.</summary>
public abstract class ScannerGroupBase
{
	/// <summary>The group ID (<c>id</c>).</summary>
	[JsonPropertyName("id")]
	public int Id { get; init; }

	/// <summary>The group UUID (<c>uuid</c>).</summary>
	[JsonPropertyName("uuid")]
	public string? Uuid { get; init; }

	/// <summary>The group name (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The group type (<c>type</c>), <c>load_balancing</c>.</summary>
	[JsonPropertyName("type")]
	public string? Type { get; init; }

	/// <summary>The owner's UUID (<c>owner_uuid</c>).</summary>
	[JsonPropertyName("owner_uuid")]
	public string? OwnerUuid { get; init; }

	/// <summary>The network the group belongs to (<c>network_name</c>).</summary>
	[JsonPropertyName("network_name")]
	public string? NetworkName { get; init; }

	/// <summary>The default permissions on the group (<c>default_permissions</c>).</summary>
	[JsonPropertyName("default_permissions")]
	public int? DefaultPermissions { get; init; }

	/// <summary>The current user's permissions on the group (<c>user_permissions</c>).</summary>
	[JsonPropertyName("user_permissions")]
	public int? UserPermissions { get; init; }

	/// <summary>Whether the group is shared (<c>shared</c>): <c>1</c> shared, <c>0</c> not.</summary>
	[JsonPropertyName("shared")]
	public int? Shared { get; init; }

	/// <summary>Whether the group can scan web applications (<c>supports_webapp</c>).</summary>
	[JsonPropertyName("supports_webapp")]
	public bool? SupportsWebapp { get; init; }
}
