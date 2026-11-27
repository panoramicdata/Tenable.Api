using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>An option to stage for a checker or attack type in a security profile.</summary>
public sealed class ProfileOptionRequest
{
	/// <summary>The code name of the option, for example <c>O-COMPUTERS-WHITELIST</c> (<c>codename</c>).</summary>
	[JsonPropertyName("codename")]
	public required string Codename { get; init; }

	/// <summary>The ID of the directory that the option applies to, or <see langword="null"/> to apply it to all directories (<c>directoryId</c>).</summary>
	[JsonPropertyName("directoryId")]
	public int? DirectoryId { get; init; }

	/// <summary>The value of the option, as a JSON-encoded string (<c>value</c>).</summary>
	[JsonPropertyName("value")]
	public required string Value { get; init; }

	/// <summary>The type of the option value (<c>valueType</c>).</summary>
	[JsonPropertyName("valueType")]
	public required string ValueType { get; init; }
}
