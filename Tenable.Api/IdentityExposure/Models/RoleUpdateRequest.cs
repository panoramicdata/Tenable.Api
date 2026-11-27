using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>Renames or redescribes a role (<c>PATCH api/roles/{id}</c>); <see langword="null"/> properties are left unchanged.</summary>
public sealed class RoleUpdateRequest
{
	/// <summary>The name of the role (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>A description of the role (<c>description</c>).</summary>
	[JsonPropertyName("description")]
	public string? Description { get; init; }
}
