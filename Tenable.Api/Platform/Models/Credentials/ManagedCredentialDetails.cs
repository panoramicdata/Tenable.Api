using System.Text.Json;
using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Credentials;

/// <summary>A managed credential with its settings and grants (<c>GET credentials/{uuid}</c>).</summary>
public sealed class ManagedCredentialDetails
{
	/// <summary>The credential name (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The credential description (<c>description</c>).</summary>
	[JsonPropertyName("description")]
	public string? Description { get; init; }

	/// <summary>The credential category (<c>category</c>).</summary>
	[JsonPropertyName("category")]
	public CredentialLabel? Category { get; init; }

	/// <summary>The credential type (<c>type</c>).</summary>
	[JsonPropertyName("type")]
	public CredentialLabel? Type { get; init; }

	/// <summary>Whether the credential was created while configuring a scan rather than as a managed one (<c>ad_hoc</c>).</summary>
	[JsonPropertyName("ad_hoc")]
	public bool? AdHoc { get; init; }

	/// <summary>The caller's permissions on the credential (<c>user_permissions</c>).</summary>
	[JsonPropertyName("user_permissions")]
	public int? UserPermissions { get; init; }

	/// <summary>
	/// The credential's settings (<c>settings</c>), which vary by type (for Windows: <c>domain</c>, <c>username</c>,
	/// <c>auth_method</c> and a masked <c>password</c>).
	/// </summary>
	[JsonPropertyName("settings")]
	public JsonElement? Settings { get; init; }

	/// <summary>The users and groups granted permissions on the credential (<c>permissions</c>).</summary>
	[JsonPropertyName("permissions")]
	public IReadOnlyList<CredentialGrant> Permissions { get; init; } = [];
}
