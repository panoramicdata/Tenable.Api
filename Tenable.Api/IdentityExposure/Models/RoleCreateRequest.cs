using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>A role to create (<c>POST api/roles</c>).</summary>
public sealed class RoleCreateRequest
{
	/// <summary>The name of the role (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public required string Name { get; init; }

	/// <summary>A description of the role (<c>description</c>).</summary>
	[JsonPropertyName("description")]
	public required string Description { get; init; }
}
