using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Tags;

/// <summary>The asset properties dynamic tag values can filter on (<c>GET tags/assets/filters</c>).</summary>
public sealed class AssetTagFilterList
{
	/// <summary>The filters (<c>filters</c>).</summary>
	[JsonPropertyName("filters")]
	public IReadOnlyList<AssetTagFilter> Filters { get; init; } = [];
}
