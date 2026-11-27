using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Credentials;

/// <summary>The properties shared by a listed managed credential and its details.</summary>
public abstract class ManagedCredentialBase
{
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

	/// <summary>The caller's permissions on the credential (<c>user_permissions</c>).</summary>
	[JsonPropertyName("user_permissions")]
	public int? UserPermissions { get; init; }
}
