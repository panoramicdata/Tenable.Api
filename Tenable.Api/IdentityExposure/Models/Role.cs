using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>A role: a named set of permissions given to users.</summary>
public sealed class Role
{
	/// <summary>The ID of the role (<c>id</c>).</summary>
	[JsonPropertyName("id")]
	public int Id { get; init; }

	/// <summary>The name of the role (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The description of the role (<c>description</c>).</summary>
	[JsonPropertyName("description")]
	public string? Description { get; init; }

	/// <summary>The permissions that the role grants (<c>permissions</c>).</summary>
	[JsonPropertyName("permissions")]
	public IReadOnlyList<RolePermissionEntry> Permissions { get; init; } = [];
}
