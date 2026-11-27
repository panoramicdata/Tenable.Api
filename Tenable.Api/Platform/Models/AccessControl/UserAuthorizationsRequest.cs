using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.AccessControl;

/// <summary>How a user may sign in (<c>PUT users/{user_id}/authorizations</c>): <see langword="true"/> grants, <see langword="false"/> revokes.</summary>
public sealed class UserAuthorizationsRequest
{
	/// <summary>Whether API key authentication is allowed (<c>api_permitted</c>).</summary>
	[JsonPropertyName("api_permitted")]
	public required bool ApiPermitted { get; init; }

	/// <summary>Whether username and password sign-in is allowed (<c>password_permitted</c>).</summary>
	[JsonPropertyName("password_permitted")]
	public required bool PasswordPermitted { get; init; }

	/// <summary>Whether SAML single sign-on is allowed (<c>saml_permitted</c>).</summary>
	[JsonPropertyName("saml_permitted")]
	public required bool SamlPermitted { get; init; }

	/// <summary>Whether the user must enrol in two-factor authentication (<c>mfa_enrollment_required</c>).</summary>
	[JsonPropertyName("mfa_enrollment_required")]
	public bool? MfaEnrollmentRequired { get; init; }
}
