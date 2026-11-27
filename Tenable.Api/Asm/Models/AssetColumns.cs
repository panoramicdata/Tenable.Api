using System.Text.Json.Serialization;

namespace Tenable.Api.Asm.Models;

/// <summary>The asset properties ASM filters, sorts and exports by (<c>GET columns</c>).</summary>
public sealed class AssetColumns
{
	/// <summary>The property names (<c>columns</c>), such as <c>bd.original_hostname</c>.</summary>
	[JsonPropertyName("columns")]
	public IReadOnlyList<string> Columns { get; init; } = [];
}
