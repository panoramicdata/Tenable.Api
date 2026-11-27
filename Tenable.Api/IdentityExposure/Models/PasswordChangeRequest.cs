using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>Changes the password of the current user (<c>PATCH api/users/password</c>).</summary>
public sealed class PasswordChangeRequest
{
	/// <summary>The current password (<c>oldPassword</c>).</summary>
	[JsonPropertyName("oldPassword")]
	public required string OldPassword { get; init; }

	/// <summary>The new password. It must contain at least 12 characters, including a lowercase letter, an uppercase letter, a number and a special character (<c>newPassword</c>).</summary>
	[JsonPropertyName("newPassword")]
	public required string NewPassword { get; init; }
}
