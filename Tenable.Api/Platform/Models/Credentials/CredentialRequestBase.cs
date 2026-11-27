using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Credentials;

/// <summary>The optional values shared by <see cref="CredentialCreateRequest"/> and <see cref="CredentialUpdateRequest"/>.</summary>
public abstract class CredentialRequestBase
{
	/// <summary>The credential description (<c>description</c>).</summary>
	[JsonPropertyName("description")]
	public string? Description { get; init; }

	/// <summary>
	/// The users and groups to grant permissions on the credential (<c>permissions</c>); on create, Tenable grants the caller
	/// when <see langword="null"/>.
	/// </summary>
	[JsonPropertyName("permissions")]
	public IReadOnlyList<CredentialGrant>? Permissions { get; init; }
}
