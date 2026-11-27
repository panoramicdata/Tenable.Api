using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.AccessControl;

/// <summary>A standard or custom role and the privileges it grants.</summary>
public sealed class Role
{
	/// <summary>The role name (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The role UUID (<c>uuid</c>).</summary>
	[JsonPropertyName("uuid")]
	public string? Uuid { get; init; }

	/// <summary>The role description (<c>description</c>).</summary>
	[JsonPropertyName("description")]
	public string? Description { get; init; }

	/// <summary>The privileges granted (<c>role_permission_strings</c>), such as <c>VM.VM_SCAN.VM_SCAN.READ</c>.</summary>
	[JsonPropertyName("role_permission_strings")]
	public IReadOnlyList<string> RolePermissionStrings { get; init; } = [];

	/// <summary>The role type (<c>type</c>): <c>STANDARD</c> or <c>CUSTOM</c>.</summary>
	[JsonPropertyName("type")]
	public string? Type { get; init; }

	/// <summary>The role status (<c>status</c>): <c>ENABLED</c> or <c>DISABLED</c>.</summary>
	[JsonPropertyName("status")]
	public string? Status { get; init; }

	/// <summary>The UUID of the role's container (<c>containerUuid</c>).</summary>
	[JsonPropertyName("containerUuid")]
	public string? ContainerUuid { get; init; }
}
