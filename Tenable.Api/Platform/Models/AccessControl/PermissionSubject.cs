using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.AccessControl;

/// <summary>A user, user group or everyone, to whom a permission is granted.</summary>
public sealed class PermissionSubject
{
	/// <summary>The kind of subject (<c>type</c>).</summary>
	[JsonPropertyName("type")]
	public PermissionSubjectType? Type { get; init; }

	/// <summary>The user or group UUID (<c>uuid</c>); only for <see cref="PermissionSubjectType.User"/> and <see cref="PermissionSubjectType.UserGroup"/>.</summary>
	[JsonPropertyName("uuid")]
	public string? Uuid { get; init; }

	/// <summary>The user or group name (<c>name</c>); only for <see cref="PermissionSubjectType.User"/> and <see cref="PermissionSubjectType.UserGroup"/>.</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }
}
