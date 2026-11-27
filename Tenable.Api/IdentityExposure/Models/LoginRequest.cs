using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>The credentials to sign in with (<c>POST api/login</c>).</summary>
public sealed class LoginRequest
{
	/// <summary>The password of the user (<c>password</c>).</summary>
	[JsonPropertyName("password")]
	public required string Password { get; init; }

	/// <summary>The email address of the user (<c>email</c>).</summary>
	[JsonPropertyName("email")]
	public required string Email { get; init; }
}
