using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>An option of a checker or attack type in a security profile.</summary>
public abstract class ProfileOption
{
	/// <summary>The ID of the option (<c>id</c>).</summary>
	[JsonPropertyName("id")]
	public int Id { get; init; }

	/// <summary>The code name of the option, for example <c>O-CRITICITY</c> (<c>codename</c>).</summary>
	[JsonPropertyName("codename")]
	public string? Codename { get; init; }

	/// <summary>The ID of the security profile that the option belongs to (<c>profileId</c>).</summary>
	[JsonPropertyName("profileId")]
	public int? ProfileId { get; init; }

	/// <summary>The ID of the directory that the option applies to, or <see langword="null"/> if it applies to all directories (<c>directoryId</c>).</summary>
	[JsonPropertyName("directoryId")]
	public int? DirectoryId { get; init; }

	/// <summary>The value of the option, as a JSON-encoded string (<c>value</c>).</summary>
	[JsonPropertyName("value")]
	public string? Value { get; init; }

	/// <summary>The type of the option value (<c>valueType</c>).</summary>
	[JsonPropertyName("valueType")]
	public string? ValueType { get; init; }

	/// <summary>The localized name of the option (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The localized description of the option (<c>description</c>).</summary>
	[JsonPropertyName("description")]
	public string? Description { get; init; }

	/// <summary>Translations of the option's name and description (<c>translations</c>).</summary>
	[JsonPropertyName("translations")]
	public IReadOnlyList<string> Translations { get; init; } = [];

	/// <summary>Whether the option is pending and has not been committed (<c>staged</c>).</summary>
	[JsonPropertyName("staged")]
	public bool? Staged { get; init; }
}
