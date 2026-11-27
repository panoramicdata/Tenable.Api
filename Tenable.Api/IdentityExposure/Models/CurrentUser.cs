using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>The current user, with the roles and permissions they hold.</summary>
public sealed class CurrentUser
{
	/// <summary>The ID of the user (<c>id</c>).</summary>
	[JsonPropertyName("id")]
	public int Id { get; init; }

	/// <summary>The last name of the user (<c>surname</c>).</summary>
	[JsonPropertyName("surname")]
	public string? Surname { get; init; }

	/// <summary>The first name of the user (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The email address of the user (<c>email</c>).</summary>
	[JsonPropertyName("email")]
	public string? Email { get; init; }

	/// <summary>The authentication provider of the user: <c>tenable</c> for a Tenable Identity Exposure account, <c>ldap</c>, <c>saml</c>, or <c>tone</c> for a Tenable One account (<c>provider</c>).</summary>
	[JsonPropertyName("provider")]
	public string? Provider { get; init; }

	/// <summary>Whether the lockout policy has locked the user account (<c>lockedOut</c>).</summary>
	[JsonPropertyName("lockedOut")]
	public bool? LockedOut { get; init; }

	/// <summary>The department of the user (<c>department</c>).</summary>
	[JsonPropertyName("department")]
	public string? Department { get; init; }

	/// <summary>The roles assigned to the user (<c>roles</c>).</summary>
	[JsonPropertyName("roles")]
	public IReadOnlyList<Role> Roles { get; init; } = [];

	/// <summary>A short biography of the user (<c>biography</c>).</summary>
	[JsonPropertyName("biography")]
	public string? Biography { get; init; }

	/// <summary>Whether the user account is active (<c>active</c>).</summary>
	[JsonPropertyName("active")]
	public bool? Active { get; init; }

	/// <summary>The identifier that the user signs in with (<c>identifier</c>).</summary>
	[JsonPropertyName("identifier")]
	public string? Identifier { get; init; }

	/// <summary>The version of the end-user license agreement (EULA) that the user has accepted (<c>eulaVersion</c>).</summary>
	[JsonPropertyName("eulaVersion")]
	public int? EulaVersion { get; init; }

	/// <summary>Whether the user is an internal account (<c>internal</c>).</summary>
	[JsonPropertyName("internal")]
	public bool? Internal { get; init; }

	/// <summary>The user name of the user in Tenable Cloud, or <see langword="null"/> (<c>tenableCloudUserName</c>).</summary>
	[JsonPropertyName("tenableCloudUserName")]
	public string? TenableCloudUserName { get; init; }

	/// <summary>The version of the release notes that the user last read, or <see langword="null"/> (<c>latestReadReleaseNotesVersion</c>).</summary>
	[JsonPropertyName("latestReadReleaseNotesVersion")]
	public string? LatestReadReleaseNotesVersion { get; init; }
}
