using System.Text.Json.Serialization;

namespace Tenable.Api.ExposureManagement.Models;

/// <summary>The properties an Exposure Management inventory search or export can filter on.</summary>
public sealed class InventoryPropertyList
{
	/// <summary>The properties (<c>data</c>).</summary>
	[JsonPropertyName("data")]
	public IReadOnlyList<InventoryProperty> Data { get; init; } = [];
}
