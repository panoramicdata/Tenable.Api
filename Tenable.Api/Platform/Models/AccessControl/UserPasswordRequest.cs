using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.AccessControl;

/// <summary>A user's new password (<c>PUT users/{user_uuid}/chpasswd</c>).</summary>
public sealed class UserPasswordRequest
{
	/// <summary>
	/// The new password (<c>password</c>): at least 12 characters with an uppercase letter, a lowercase letter, a number
	/// and a symbol.
	/// </summary>
	[JsonPropertyName("password")]
	public required string Password { get; init; }

	/// <summary>Whether the user must change the password at next sign-in (<c>temporary</c>); Tenable's default is <see langword="false"/>.</summary>
	[JsonPropertyName("temporary")]
	public bool? Temporary { get; init; }
}
