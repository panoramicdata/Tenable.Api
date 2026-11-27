using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Credentials;

/// <summary>The system name and display name of a credential category or type.</summary>
public sealed class CredentialLabel
{
	/// <summary>The system name (<c>id</c>), such as <c>Windows</c>.</summary>
	[JsonPropertyName("id")]
	public string? Id { get; init; }

	/// <summary>The display name (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }
}
