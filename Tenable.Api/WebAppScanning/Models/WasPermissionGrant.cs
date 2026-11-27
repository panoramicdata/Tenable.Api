using System.Text.Json.Serialization;

namespace Tenable.Api.WebAppScanning.Models;

/// <summary>The permission of a user or group on a scan configuration or template.</summary>
public sealed class WasPermissionGrant
{
	/// <summary><c>user</c> or <c>group</c> (<c>entity</c>).</summary>
	[JsonPropertyName("entity")]
	public string? Entity { get; init; }

	/// <summary>The UUID of the user or group (<c>entity_id</c>).</summary>
	[JsonPropertyName("entity_id")]
	public Guid? EntityId { get; init; }

	/// <summary><c>no_access</c>, <c>view</c>, <c>control</c> or <c>configure</c> (<c>level</c>).</summary>
	[JsonPropertyName("level")]
	public string? Level { get; init; }

	/// <summary>The UUID of the permission (<c>permissions_id</c>).</summary>
	[JsonPropertyName("permissions_id")]
	public Guid? PermissionsId { get; init; }
}
