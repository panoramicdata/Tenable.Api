using System.Text.Json.Serialization;

namespace Tenable.Api.ExposureManagement.Models;

/// <summary>The query and filters of an inventory search or export.</summary>
public sealed class InventorySearchRequest
{
	/// <summary>The query (<c>query</c>).</summary>
	[JsonPropertyName("query")]
	public InventoryQuery? Query { get; init; }

	/// <summary>The property filters (<c>filters</c>).</summary>
	[JsonPropertyName("filters")]
	public IReadOnlyList<InventoryFilter>? Filters { get; init; }
}
