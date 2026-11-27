using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>Changes a user (<c>PATCH api/users/{id}</c>); <see langword="null"/> properties are left unchanged.</summary>
public sealed class UserUpdateRequest
{
	/// <summary>The last name of the user (<c>surname</c>).</summary>
	[JsonPropertyName("surname")]
	public string? Surname { get; init; }

	/// <summary>The first name of the user (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>A new password for the user. It must contain at least 12 characters, including a lowercase letter, an uppercase letter, a number and a special character (<c>password</c>).</summary>
	[JsonPropertyName("password")]
	public string? Password { get; init; }

	/// <summary>The email address of the user, which the user signs in with (<c>email</c>).</summary>
	[JsonPropertyName("email")]
	public string? Email { get; init; }

	/// <summary>The department of the user (<c>department</c>).</summary>
	[JsonPropertyName("department")]
	public string? Department { get; init; }

	/// <summary>A short biography of the user (<c>biography</c>).</summary>
	[JsonPropertyName("biography")]
	public string? Biography { get; init; }

	/// <summary>Whether the user account is active (<c>active</c>).</summary>
	[JsonPropertyName("active")]
	public bool? Active { get; init; }

	/// <summary>Whether the user account is locked out. Set to <see langword="false"/> to unlock an account that the lockout policy has locked (<c>lockedOut</c>).</summary>
	[JsonPropertyName("lockedOut")]
	public bool? LockedOut { get; init; }
}
