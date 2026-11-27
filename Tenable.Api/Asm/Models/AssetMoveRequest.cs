using System.Text.Json.Serialization;

namespace Tenable.Api.Asm.Models;

/// <summary>Moves or copies ASM assets, given by ID, to another inventory (<c>POST asset/bulkmove</c>).</summary>
public sealed class AssetMoveRequest : AssetMoveRequestBase
{
	/// <summary>The asset IDs, 1 to 100 (<c>asset_ids</c>).</summary>
	[JsonPropertyName("asset_ids")]
	public required IReadOnlyList<string> AssetIds { get; init; }
}
