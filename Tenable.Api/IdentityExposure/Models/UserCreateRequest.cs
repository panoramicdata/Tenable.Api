using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>A user to create (<c>POST api/users</c>).</summary>
public sealed class UserCreateRequest
{
	/// <summary>The last name of the user (<c>surname</c>).</summary>
	[JsonPropertyName("surname")]
	public required string Surname { get; init; }

	/// <summary>The first name of the user (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public required string Name { get; init; }

	/// <summary>The email address of the user, which the user signs in with (<c>email</c>).</summary>
	[JsonPropertyName("email")]
	public required string Email { get; init; }

	/// <summary>The password of the user. It must contain at least 12 characters, including a lowercase letter, an uppercase letter, a number and a special character (<c>password</c>).</summary>
	[JsonPropertyName("password")]
	public required string Password { get; init; }

	/// <summary>The department of the user (<c>department</c>).</summary>
	[JsonPropertyName("department")]
	public string? Department { get; init; }

	/// <summary>A short biography of the user (<c>biography</c>).</summary>
	[JsonPropertyName("biography")]
	public string? Biography { get; init; }

	/// <summary>Whether the user account is active (<c>active</c>).</summary>
	[JsonPropertyName("active")]
	public bool? Active { get; init; }
}
