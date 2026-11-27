using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Credentials;

/// <summary>The properties shared by a credential type's settings and the inputs of their options.</summary>
public abstract class CredentialFieldBase
{
	/// <summary>The field's system name (<c>id</c>); the key to use in a credential's settings.</summary>
	[JsonPropertyName("id")]
	public string? Id { get; init; }

	/// <summary>The field's display name (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>How the user interface prompts for the value (<c>type</c>), such as <c>text</c>, <c>password</c>, <c>select</c> or <c>file</c>.</summary>
	[JsonPropertyName("type")]
	public string? Type { get; init; }

	/// <summary>Whether a value is required (<c>required</c>); optional when absent.</summary>
	[JsonPropertyName("required")]
	public bool? Required { get; init; }

	/// <summary>An example value (<c>placeholder</c>).</summary>
	[JsonPropertyName("placeholder")]
	public string? Placeholder { get; init; }
}
