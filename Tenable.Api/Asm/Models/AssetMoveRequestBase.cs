using System.Text.Json.Serialization;

namespace Tenable.Api.Asm.Models;

/// <summary>The target shared by the requests that move or copy ASM assets to another inventory.</summary>
public abstract class AssetMoveRequestBase
{
	/// <summary>The inventory to move or copy the assets to (<c>target_inventory_id</c>).</summary>
	[JsonPropertyName("target_inventory_id")]
	public required int TargetInventoryId { get; init; }

	/// <summary>When <see langword="true"/>, the assets are copied and stay unarchived in the current inventory (<c>copy_instead</c>).</summary>
	[JsonPropertyName("copy_instead")]
	public bool? CopyInstead { get; init; }
}
