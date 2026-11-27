using System.Text.Json.Serialization;

namespace Tenable.Api.Asm.Models;

/// <summary>The ASM inventories of the user (<c>GET inventories/list</c>).</summary>
public sealed class InventoryList
{
	/// <summary>One page of inventories (<c>list</c>).</summary>
	[JsonPropertyName("list")]
	public IReadOnlyList<Inventory> Inventories { get; init; } = [];

	/// <summary>How many inventories match (<c>total</c>).</summary>
	[JsonPropertyName("total")]
	public int? Total { get; init; }

	/// <summary>The current inventory (<c>actualInventory</c>).</summary>
	[JsonPropertyName("actualInventory")]
	public Inventory? CurrentInventory { get; init; }

	/// <summary>How many suggestions are unseen (<c>unseen_suggestions</c>).</summary>
	[JsonPropertyName("unseen_suggestions")]
	public int? UnseenSuggestions { get; init; }

	/// <summary>The user's default inventory (<c>default_inventory_id</c>).</summary>
	[JsonPropertyName("default_inventory_id")]
	public int? DefaultInventoryId { get; init; }
}
