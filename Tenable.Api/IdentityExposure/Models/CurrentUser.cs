using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>The current user, with the roles and permissions they hold.</summary>
public sealed class CurrentUser : UserAccount
{
	/// <summary>The roles assigned to the user (<c>roles</c>).</summary>
	[JsonPropertyName("roles")]
	public IReadOnlyList<Role> Roles { get; init; } = [];

	/// <summary>Whether the user is an internal account (<c>internal</c>).</summary>
	[JsonPropertyName("internal")]
	public bool? Internal { get; init; }

	/// <summary>The user name of the user in Tenable Cloud, or <see langword="null"/> (<c>tenableCloudUserName</c>).</summary>
	[JsonPropertyName("tenableCloudUserName")]
	public string? TenableCloudUserName { get; init; }
}
