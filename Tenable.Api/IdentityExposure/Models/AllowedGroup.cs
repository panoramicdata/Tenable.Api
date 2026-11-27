using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>A directory group whose members may sign in, with the roles and profile they get.</summary>
public sealed class AllowedGroup
{
	/// <summary>The name of the group (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The IDs of the default roles for users in the group (<c>defaultRoleIds</c>).</summary>
	[JsonPropertyName("defaultRoleIds")]
	public IReadOnlyList<int>? DefaultRoleIds { get; init; }

	/// <summary>The ID of the default security profile for users in the group (<c>defaultProfileId</c>).</summary>
	[JsonPropertyName("defaultProfileId")]
	public int? DefaultProfileId { get; init; }
}
