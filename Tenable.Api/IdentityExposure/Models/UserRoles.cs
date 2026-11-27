using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>The roles of a user (<c>PUT api/users/{id}/roles</c>).</summary>
public sealed class UserRoles
{
	/// <summary>The IDs of the roles to assign to the user. The list replaces the user's current roles (<c>roles</c>).</summary>
	[JsonPropertyName("roles")]
	public IReadOnlyList<int>? Roles { get; init; }
}
