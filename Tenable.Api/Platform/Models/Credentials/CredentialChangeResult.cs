using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Credentials;

/// <summary>What a managed credential write returned: the new UUID, or whether it updated or deleted.</summary>
public sealed class CredentialChangeResult
{
	/// <summary>The created credential's UUID (<c>uuid</c>); only on create.</summary>
	[JsonPropertyName("uuid")]
	public string? Uuid { get; init; }

	/// <summary>Whether the credential was updated (<c>updated</c>); only on update.</summary>
	[JsonPropertyName("updated")]
	public bool? Updated { get; init; }

	/// <summary>Whether the credential was deleted (<c>deleted</c>); only on delete.</summary>
	[JsonPropertyName("deleted")]
	public bool? Deleted { get; init; }
}
