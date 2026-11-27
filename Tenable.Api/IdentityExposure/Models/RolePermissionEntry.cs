using System.Text.Json;
using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>A permission of a role: an action on an entity type, optionally limited to some entities.</summary>
public sealed class RolePermissionEntry
{
	/// <summary>The type of entity that the permission applies to, for example <c>dashboard</c> or <c>api-key</c> (<c>entityName</c>).</summary>
	[JsonPropertyName("entityName")]
	public string? EntityName { get; init; }

	/// <summary>The action that the permission grants, such as <c>read</c> or <c>edit</c> (<c>action</c>).</summary>
	[JsonPropertyName("action")]
	public string? Action { get; init; }

	/// <summary>The IDs of the entities that the permission applies to, or <see langword="null"/> for all entities of that type. Each ID must exist, and an empty list grants no access (<c>entityIds</c>).</summary>
	[JsonPropertyName("entityIds")]
	public IReadOnlyList<JsonElement>? EntityIds { get; init; }

	/// <summary>A dynamic reference in place of fixed entity IDs. The value <c>self-user-id</c> refers to the current user (<c>dynamicId</c>).</summary>
	[JsonPropertyName("dynamicId")]
	public string? DynamicId { get; init; }
}
