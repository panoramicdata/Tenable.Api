using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.AccessControl;

/// <summary>The optional values shared by <see cref="RoleCreateRequest"/> and <see cref="RoleUpdateRequest"/>.</summary>
public abstract class RoleRequestBase
{
	/// <summary>The role description (<c>description</c>).</summary>
	[JsonPropertyName("description")]
	public string? Description { get; init; }

	/// <summary>The role type (<c>type</c>); <c>CUSTOM</c> for a custom role.</summary>
	[JsonPropertyName("type")]
	public string? Type { get; init; }

	/// <summary>The role status (<c>status</c>): <c>ENABLED</c> or <c>DISABLED</c>.</summary>
	[JsonPropertyName("status")]
	public string? Status { get; init; }
}
