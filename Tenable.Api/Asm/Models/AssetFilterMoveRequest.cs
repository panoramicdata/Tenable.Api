using System.Text.Json.Serialization;

namespace Tenable.Api.Asm.Models;

/// <summary>Moves or copies the ASM assets a filter selects to another inventory (<c>POST asset/bulkmovefilter</c>).</summary>
public sealed class AssetFilterMoveRequest : AssetMoveRequestBase
{
	/// <summary>The filters that select the assets (<c>filters</c>).</summary>
	[JsonPropertyName("filters")]
	public required IReadOnlyList<AsmFilter> Filters { get; init; }
}
