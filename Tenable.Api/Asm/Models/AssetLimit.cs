using System.Text.Json.Serialization;

namespace Tenable.Api.Asm.Models;

/// <summary>The asset limit of the current ASM inventory (<c>GET inventory/limit</c>).</summary>
public sealed class AssetLimit
{
	/// <summary>The most assets the inventory may hold (<c>asset_limit</c>).</summary>
	[JsonPropertyName("asset_limit")]
	public long? Limit { get; init; }

	/// <summary>Whether the limit is reached (<c>limit_reached</c>).</summary>
	[JsonPropertyName("limit_reached")]
	public bool? LimitReached { get; init; }
}
