using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Credentials;

/// <summary>A credential type and the settings it takes.</summary>
public sealed class CredentialType
{
	/// <summary>The type's system name (<c>id</c>), used as a credential's type.</summary>
	[JsonPropertyName("id")]
	public string? Id { get; init; }

	/// <summary>The type's display name (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The most credentials of this type one scan or policy can hold (<c>max</c>).</summary>
	[JsonPropertyName("max")]
	public int? Max { get; init; }

	/// <summary>The settings the type takes (<c>configuration</c>).</summary>
	[JsonPropertyName("configuration")]
	public IReadOnlyList<CredentialSetting> Configuration { get; init; } = [];

	/// <summary>Whether the user interface shows the settings expanded (<c>expand_settings</c>).</summary>
	[JsonPropertyName("expand_settings")]
	public bool? ExpandSettings { get; init; }
}
