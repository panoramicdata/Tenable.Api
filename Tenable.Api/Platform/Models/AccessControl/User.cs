using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.AccessControl;

/// <summary>
/// A user. A caller without the Administrator role sees only <see cref="Uuid"/>, <see cref="Id"/>,
/// <see cref="Username"/> and <see cref="Email"/> of other users.
/// </summary>
public sealed class User
{
	/// <summary>The user UUID (<c>uuid</c>).</summary>
	[JsonPropertyName("uuid")]
	public string? Uuid { get; init; }

	/// <summary>The user ID (<c>id</c>).</summary>
	[JsonPropertyName("id")]
	public int? Id { get; init; }

	/// <summary>The username (<c>user_name</c>); the same as <see cref="Username"/>.</summary>
	[JsonPropertyName("user_name")]
	public string? AccountName { get; init; }

	/// <summary>The username (<c>username</c>).</summary>
	[JsonPropertyName("username")]
	public string? Username { get; init; }

	/// <summary>The email address (<c>email</c>); when empty, Tenable uses the username.</summary>
	[JsonPropertyName("email")]
	public string? Email { get; init; }

	/// <summary>The user's name (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The user type (<c>type</c>); only <c>local</c> is supported.</summary>
	[JsonPropertyName("type")]
	public string? Type { get; init; }

	/// <summary>The user role as a number (<c>permissions</c>), such as 16 (Basic), 40 (Scan Manager) or 64 (Administrator).</summary>
	[JsonPropertyName("permissions")]
	public int? Permissions { get; init; }

	/// <summary>The roles assigned (<c>rbac_roles</c>); only when listing with roles.</summary>
	[JsonPropertyName("rbac_roles")]
	public IReadOnlyList<UserRoleSummary> RbacRoles { get; init; } = [];

	/// <summary>Whether the user may sign in to the user interface (<c>ui_permitted</c>).</summary>
	[JsonPropertyName("ui_permitted")]
	public bool? UiPermitted { get; init; }

	/// <summary>Whether the user must sign in to the user interface with SAML (<c>ui_saml_only</c>).</summary>
	[JsonPropertyName("ui_saml_only")]
	public bool? UiSamlOnly { get; init; }

	/// <summary>Whether the user may authenticate with API keys (<c>api_permitted</c>).</summary>
	[JsonPropertyName("api_permitted")]
	public bool? ApiPermitted { get; init; }

	/// <summary>When the user last failed to sign in, in Unix milliseconds (<c>last_login_attempt</c>).</summary>
	[JsonPropertyName("last_login_attempt")]
	public long? LastLoginAttempt { get; init; }

	/// <summary>Failed sign-ins since the last successful one (<c>login_fail_count</c>).</summary>
	[JsonPropertyName("login_fail_count")]
	public int? LoginFailCount { get; init; }

	/// <summary>Failed sign-ins in all (<c>login_fail_total</c>).</summary>
	[JsonPropertyName("login_fail_total")]
	public int? LoginFailTotal { get; init; }

	/// <summary>When the user last authenticated with API keys, in Unix milliseconds (<c>last_apikey_access</c>).</summary>
	[JsonPropertyName("last_apikey_access")]
	public long? LastApiKeyAccess { get; init; }

	/// <summary>Whether the account is enabled (<c>enabled</c>).</summary>
	[JsonPropertyName("enabled")]
	public bool? Enabled { get; init; }

	/// <summary>Whether the account cannot be deleted (<c>undeletable</c>).</summary>
	[JsonPropertyName("undeletable")]
	public bool? Undeletable { get; init; }

	/// <summary>The two-factor authentication settings (<c>two_factor</c>).</summary>
	[JsonPropertyName("two_factor")]
	public UserTwoFactor? TwoFactor { get; init; }

	/// <summary>The UUIDs of the user's groups (<c>group_uuids</c>).</summary>
	[JsonPropertyName("group_uuids")]
	public IReadOnlyList<string> GroupUuids { get; init; } = [];

	/// <summary>Whether the user is locked out of the user interface (<c>lockout</c>): 1 when locked out, else 0.</summary>
	[JsonPropertyName("lockout")]
	public int? Lockout { get; init; }

	/// <summary>The UUID of the user's container (<c>container_uuid</c>).</summary>
	[JsonPropertyName("container_uuid")]
	public string? ContainerUuid { get; init; }

	/// <summary>When the user last signed in, in Unix milliseconds (<c>lastlogin</c>).</summary>
	[JsonPropertyName("lastlogin")]
	public long? LastLogin { get; init; }

	/// <summary>The user's saved user interface preferences, as text values (<c>preferences</c>).</summary>
	[JsonPropertyName("preferences")]
	public IReadOnlyDictionary<string, string> Preferences { get; init; } = new Dictionary<string, string>();

	/// <summary>The user UUID (<c>uuid_id</c>).</summary>
	[JsonPropertyName("uuid_id")]
	public string? UuidId { get; init; }

	/// <summary>The object type (<c>object</c>), such as <c>user</c>.</summary>
	[JsonPropertyName("object")]
	public string? ObjectType { get; init; }
}
