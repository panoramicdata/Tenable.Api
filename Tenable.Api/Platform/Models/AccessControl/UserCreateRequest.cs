using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.AccessControl;

/// <summary>The user to create (<c>POST users</c>).</summary>
public sealed class UserCreateRequest
{
	/// <summary>The login name (<c>username</c>), as <c>name@domain</c> with a domain approved for the container.</summary>
	[JsonPropertyName("username")]
	public required string Username { get; init; }

	/// <summary>
	/// The initial password (<c>password</c>): at least 12 characters with an uppercase letter, a lowercase letter, a
	/// number and a symbol.
	/// </summary>
	[JsonPropertyName("password")]
	public required string Password { get; init; }

	/// <summary>The user role as a number (<c>permissions</c>); Tenable's default is 16 (Basic).</summary>
	[JsonPropertyName("permissions")]
	public int? Permissions { get; init; }

	/// <summary>The user's name (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The email address (<c>email</c>); Tenable's default is the username.</summary>
	[JsonPropertyName("email")]
	public string? Email { get; init; }
}
