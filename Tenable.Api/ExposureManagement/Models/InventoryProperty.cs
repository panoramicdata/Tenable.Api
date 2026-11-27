using System.Text.Json.Serialization;

namespace Tenable.Api.ExposureManagement.Models;

/// <summary>A property an inventory search or export can filter on.</summary>
public sealed class InventoryProperty
{
	/// <summary>The property to filter on (<c>key</c>).</summary>
	[JsonPropertyName("key")]
	public string? Key { get; init; }

	/// <summary>The display name (<c>readable_name</c>).</summary>
	[JsonPropertyName("readable_name")]
	public string? ReadableName { get; init; }

	/// <summary>An AI-generated description (<c>description</c>).</summary>
	[JsonPropertyName("description")]
	public string? Description { get; init; }

	/// <summary>The operators the property supports (<c>operators</c>).</summary>
	[JsonPropertyName("operators")]
	public IReadOnlyList<string> Operators { get; init; } = [];

	/// <summary>Whether results can be sorted by the property (<c>sortable</c>).</summary>
	[JsonPropertyName("sortable")]
	public bool? Sortable { get; init; }

	/// <summary>Whether the property can be filtered on (<c>filterable</c>).</summary>
	[JsonPropertyName("filterable")]
	public bool? Filterable { get; init; }

	/// <summary>The kind of value the property holds (<c>control</c>).</summary>
	[JsonPropertyName("control")]
	public InventoryPropertyControl? Control { get; init; }
}
