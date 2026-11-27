using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>The session token returned by signing in.</summary>
public sealed class LoginResult
{
	/// <summary>The authentication token. To authenticate later requests with it, send it in the <c>x-auth-token</c> header (<c>authToken</c>).</summary>
	[JsonPropertyName("authToken")]
	public string? AuthToken { get; init; }

	/// <summary>Whether the user must reset their password, as when an administrator created the account with a password (<c>needPasswordReset</c>).</summary>
	[JsonPropertyName("needPasswordReset")]
	public bool? NeedPasswordReset { get; init; }
}
