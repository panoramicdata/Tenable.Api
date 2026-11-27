using System.Text.Json.Serialization;

namespace Tenable.Api.ExposureManagement.Models;

/// <summary>The kind of value an inventory property holds.</summary>
public sealed class InventoryPropertyControl
{
	/// <summary>The data type: <c>STRING</c>, <c>NUMBER</c>, <c>DATE</c>, <c>BOOLEAN</c>, <c>ARRAY</c> or <c>OBJECT</c> (<c>type</c>).</summary>
	[JsonPropertyName("type")]
	public string? Type { get; init; }

	/// <summary>Whether the property can have several values (<c>multiple_allowed</c>).</summary>
	[JsonPropertyName("multiple_allowed")]
	public bool? MultipleAllowed { get; init; }

	/// <summary>The values to choose from (<c>selection</c>).</summary>
	[JsonPropertyName("selection")]
	public IReadOnlyList<InventoryPropertyValue> Selection { get; init; } = [];

	/// <summary>A pattern the values match (<c>regex</c>).</summary>
	[JsonPropertyName("regex")]
	public InventoryPropertyRegex? Regex { get; init; }
}
