using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Credentials;

/// <summary>A managed credential as listed (<c>GET credentials</c>).</summary>
public sealed class ManagedCredential
{
	/// <summary>The credential UUID (<c>uuid</c>).</summary>
	[JsonPropertyName("uuid")]
	public string? Uuid { get; init; }

	/// <summary>The credential name (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The credential description (<c>description</c>).</summary>
	[JsonPropertyName("description")]
	public string? Description { get; init; }

	/// <summary>The credential category (<c>category</c>), such as <c>Host</c>.</summary>
	[JsonPropertyName("category")]
	public CredentialLabel? Category { get; init; }

	/// <summary>The credential type (<c>type</c>), such as <c>Windows</c>.</summary>
	[JsonPropertyName("type")]
	public CredentialLabel? Type { get; init; }

	/// <summary>When the credential was created (<c>created_date</c>, epoch seconds).</summary>
	[JsonPropertyName("created_date")]
	public DateTimeOffset? CreatedDate { get; init; }

	/// <summary>Who created the credential (<c>created_by</c>).</summary>
	[JsonPropertyName("created_by")]
	public CredentialUserReference? CreatedBy { get; init; }

	/// <summary>Who last used the credential in a scan (<c>last_used_by</c>).</summary>
	[JsonPropertyName("last_used_by")]
	public CredentialUserReference? LastUsedBy { get; init; }

	/// <summary>The permissions granted on the credential (<c>permissions</c>): 32 (Can Use) or 64 (Can Edit).</summary>
	[JsonPropertyName("permissions")]
	public int? Permissions { get; init; }

	/// <summary>The caller's permissions on the credential (<c>user_permissions</c>).</summary>
	[JsonPropertyName("user_permissions")]
	public int? UserPermissions { get; init; }

	/// <summary>The caller's permissions on the credential (<c>permission</c>).</summary>
	[JsonPropertyName("permission")]
	public int? Permission { get; init; }
}
