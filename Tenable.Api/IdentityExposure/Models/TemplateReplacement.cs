using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>A placeholder of a description template (<c>&lt;%= name %&gt;</c>) and the type of its value.</summary>
public sealed class TemplateReplacement
{
	/// <summary>The name of the attack vector attribute that the placeholder stands for (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The type of the attack vector attribute value (<c>valueType</c>).</summary>
	[JsonPropertyName("valueType")]
	public string? ValueType { get; init; }
}
