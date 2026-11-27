using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.AccessControl;

/// <summary>How a user may sign in (<c>GET users/{user_id}/authorizations</c>).</summary>
public sealed class UserAuthorizations
{
	/// <summary>The UUID of the user's container (<c>account_uuid</c>).</summary>
	[JsonPropertyName("account_uuid")]
	public string? AccountUuid { get; init; }

	/// <summary>The user UUID (<c>user_uuid</c>).</summary>
	[JsonPropertyName("user_uuid")]
	public string? UserUuid { get; init; }

	/// <summary>Whether API key authentication is allowed (<c>api_permitted</c>).</summary>
	[JsonPropertyName("api_permitted")]
	public bool? ApiPermitted { get; init; }

	/// <summary>Whether username and password sign-in is allowed (<c>password_permitted</c>).</summary>
	[JsonPropertyName("password_permitted")]
	public bool? PasswordPermitted { get; init; }

	/// <summary>Whether SAML single sign-on is allowed (<c>saml_permitted</c>).</summary>
	[JsonPropertyName("saml_permitted")]
	public bool? SamlPermitted { get; init; }
}
