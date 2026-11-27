using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Tags;

/// <summary>The tags of an asset (<c>GET tags/assets/{asset_uuid}/assignments</c>).</summary>
public sealed class AssetTagList
{
	/// <summary>The tags (<c>tags</c>).</summary>
	[JsonPropertyName("tags")]
	public IReadOnlyList<AssetTag> Tags { get; init; } = [];
}
