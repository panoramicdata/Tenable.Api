using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>The change to one attribute of an AD object between an event and the event before it.</summary>
public sealed class AdObjectChange
{
	/// <summary>The name of the changed attribute, in lowercase (<c>attributeName</c>).</summary>
	[JsonPropertyName("attributeName")]
	public string? AttributeName { get; init; }

	/// <summary>The type of the attribute value (<c>valueType</c>).</summary>
	[JsonPropertyName("valueType")]
	public string? ValueType { get; init; }

	/// <summary>The values of the attribute (<c>values</c>).</summary>
	[JsonPropertyName("values")]
	public AdObjectChangeValues? Values { get; init; }
}
