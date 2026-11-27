using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>A user account.</summary>
public sealed class User : UserAccount
{
	/// <summary>The roles assigned to the user (<c>roles</c>).</summary>
	[JsonPropertyName("roles")]
	public IReadOnlyList<int> Roles { get; init; } = [];
}
