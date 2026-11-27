using System.Text.Json.Serialization;

namespace Tenable.Api.Asm.Models;

/// <summary>One page of ASM assets, with the cursors for the next and previous pages.</summary>
public class AssetPage
{
	/// <summary>The cursor to pass as <c>after</c> for the next page (<c>sortAfter</c>).</summary>
	[JsonPropertyName("sortAfter")]
	public string? SortAfter { get; init; }

	/// <summary>The cursor of the previous page (<c>sortBefore</c>).</summary>
	[JsonPropertyName("sortBefore")]
	public string? SortBefore { get; init; }

	/// <summary>Whether the licence limit cut the results short (<c>freeLimitReached</c>).</summary>
	[JsonPropertyName("freeLimitReached")]
	public bool? FreeLimitReached { get; init; }

	/// <summary>The assets (<c>assets</c>).</summary>
	[JsonPropertyName("assets")]
	public IReadOnlyList<Asset> Assets { get; init; } = [];
}
