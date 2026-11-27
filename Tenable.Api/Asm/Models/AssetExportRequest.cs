using System.Text.Json.Serialization;

namespace Tenable.Api.Asm.Models;

/// <summary>Selects the ASM assets and columns to export (<c>POST assets/export/{format}</c>).</summary>
public sealed class AssetExportRequest
{
	/// <summary>The filters that select the assets, or <see langword="null"/> for all (<c>filters</c>).</summary>
	[JsonPropertyName("filters")]
	public IReadOnlyList<AsmFilter>? Filters { get; init; }

	/// <summary>The asset properties to export, or <see langword="null"/> for the default set (<c>columns</c>).</summary>
	[JsonPropertyName("columns")]
	public IReadOnlyList<string>? Columns { get; init; }
}
