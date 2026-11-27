using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Credentials;

/// <summary>A user who created or last used a managed credential.</summary>
public sealed class CredentialUserReference
{
	/// <summary>The user ID (<c>id</c>); <see langword="null"/> when nobody has.</summary>
	[JsonPropertyName("id")]
	public int? Id { get; init; }

	/// <summary>The user's name (<c>display_name</c>).</summary>
	[JsonPropertyName("display_name")]
	public string? DisplayName { get; init; }
}
