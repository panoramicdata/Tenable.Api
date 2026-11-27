using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Credentials;

/// <summary>Permissions on a managed credential granted to a user or user group.</summary>
public sealed class CredentialGrant
{
	/// <summary>The UUID of the user or group (<c>grantee_uuid</c>); required when granting.</summary>
	[JsonPropertyName("grantee_uuid")]
	public string? GranteeUuid { get; init; }

	/// <summary>Whether the grantee is a user (<c>user</c>) or a user group (<c>group</c>) (<c>type</c>); required when granting.</summary>
	[JsonPropertyName("type")]
	public string? Type { get; init; }

	/// <summary>
	/// The permissions (<c>permissions</c>): 32 (Can Use: view and use in scans) or 64 (Can Edit: also change and delete);
	/// required when granting.
	/// </summary>
	[JsonPropertyName("permissions")]
	public int? Permissions { get; init; }

	/// <summary>The name of the user or group (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }
}
