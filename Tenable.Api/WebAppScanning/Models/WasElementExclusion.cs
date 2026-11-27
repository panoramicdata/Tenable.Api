using System.Text.Json;
using System.Text.Json.Serialization;

namespace Tenable.Api.WebAppScanning.Models;

/// <summary>A page element a scanner must not interact with.</summary>
public sealed class WasElementExclusion
{
	/// <summary>The element type; only <c>dom_element</c> (<c>element_type</c>).</summary>
	[JsonPropertyName("element_type")]
	public string? ElementType { get; init; }

	/// <summary><c>text</c> or <c>attribute</c> (<c>selector_type</c>).</summary>
	[JsonPropertyName("selector_type")]
	public string? SelectorType { get; init; }

	/// <summary>The text to match, or an object of attributes to match (<c>selector</c>).</summary>
	[JsonPropertyName("selector")]
	public JsonElement? Selector { get; init; }
}
