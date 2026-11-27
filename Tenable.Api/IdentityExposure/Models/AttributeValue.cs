using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>An attribute as a name, its value as JSON text, and the value type.</summary>
public sealed class AttributeValue
{
	/// <summary>The name of the attribute, in lowercase (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The value of the attribute, as a JSON-encoded string (<c>value</c>).</summary>
	[JsonPropertyName("value")]
	public string? Value { get; init; }

	/// <summary>The type of the attribute value (<c>valueType</c>).</summary>
	[JsonPropertyName("valueType")]
	public string? ValueType { get; init; }
}
