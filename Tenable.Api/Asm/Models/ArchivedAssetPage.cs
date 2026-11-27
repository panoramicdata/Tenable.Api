using System.Text.Json.Serialization;

namespace Tenable.Api.Asm.Models;

/// <summary>One page of archived ASM assets (<c>POST hiddenassets</c>).</summary>
public sealed class ArchivedAssetPage : AssetPage
{
	/// <summary>How many archived assets match, omitted when paging with <c>after</c> (<c>total</c>).</summary>
	[JsonPropertyName("total")]
	public long? Total { get; init; }

	/// <summary>The page size (<c>limit</c>).</summary>
	[JsonPropertyName("limit")]
	public int? Limit { get; init; }

	/// <summary>The offset of the page (<c>offset</c>).</summary>
	[JsonPropertyName("offset")]
	public int? Offset { get; init; }
}
