using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>The name of a copy of a role (<c>POST api/roles/from/{fromId}</c>).</summary>
public sealed class RoleCopyRequest
{
	/// <summary>The name of the new role (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public required string Name { get; init; }
}
