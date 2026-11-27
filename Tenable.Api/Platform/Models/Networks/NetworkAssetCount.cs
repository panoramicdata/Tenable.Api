using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Networks;

/// <summary>How many of a network's assets have not been seen for a number of days.</summary>
public sealed class NetworkAssetCount
{
	/// <summary>The assets not seen in that time (<c>numAssetsNotSeen</c>).</summary>
	[JsonPropertyName("numAssetsNotSeen")]
	public int? NumAssetsNotSeen { get; init; }

	/// <summary>
	/// All the network's assets (<c>numAssetsTotal</c>). Tenable's definition also spells it <c>numAssetstotal</c>; names are
	/// read case-insensitively, so either spelling fills this.
	/// </summary>
	[JsonPropertyName("numAssetsTotal")]
	public int? NumAssetsTotal { get; init; }
}
