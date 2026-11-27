using System.Text.Json.Serialization;

namespace Tenable.Api.Asm.Models;

/// <summary>
/// Adds tags to, or removes them from, assets chosen by ID (<c>POST tags/bulkadd</c>, <c>POST tags/bulkremove</c>).
/// </summary>
public sealed class TagAssetsRequest
{
	/// <summary>The asset IDs (<c>asset_ids</c>).</summary>
	[JsonPropertyName("asset_ids")]
	public required IReadOnlyList<string> AssetIds { get; init; }

	/// <summary>The tags (<c>tags</c>).</summary>
	[JsonPropertyName("tags")]
	public required IReadOnlyList<TagAssignment> Tags { get; init; }
}
