using System.Text.Json.Serialization;

namespace Tenable.Api.ExposureManagement.Models;

/// <summary>A property filter of an inventory search or export.</summary>
public sealed class InventoryFilter
{
	/// <summary>The property; see the property lists (<c>property</c>).</summary>
	[JsonPropertyName("property")]
	public required string Property { get; init; }

	/// <summary>The operator, such as <c>=</c>, <c>contains</c> or <c>older than</c> (<c>operator</c>).</summary>
	[JsonPropertyName("operator")]
	public required string Operator { get; init; }

	/// <summary>The values to compare with (<c>value</c>).</summary>
	[JsonPropertyName("value")]
	public required IReadOnlyList<string> Value { get; init; }
}
