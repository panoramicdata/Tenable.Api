using System.Text.Json.Serialization;

namespace Tenable.Api.Asm.Models;

/// <summary>One page of the assets in the current ASM inventory (<c>POST inventory</c>).</summary>
public sealed class InventoryAssetPage : AssetPage
{
	/// <summary>How many assets match, omitted when paging with <c>after</c> (<c>total</c>).</summary>
	[JsonPropertyName("total")]
	public long? Total { get; init; }

	/// <summary>How many matching assets are archived (<c>hiddenCount</c>).</summary>
	[JsonPropertyName("hiddenCount")]
	public long? HiddenCount { get; init; }

	/// <summary>Counts by asset kind, omitted when paging with <c>after</c> (<c>stats</c>).</summary>
	[JsonPropertyName("stats")]
	public AssetStats? Stats { get; init; }
}
