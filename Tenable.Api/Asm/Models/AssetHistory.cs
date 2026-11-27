using System.Text.Json.Serialization;

namespace Tenable.Api.Asm.Models;

/// <summary>The history of an ASM asset (<c>GET asset/{id}/history</c>).</summary>
public sealed class AssetHistory
{
	/// <summary>The events (<c>events</c>).</summary>
	[JsonPropertyName("events")]
	public IReadOnlyList<AssetEvent> Events { get; init; } = [];
}
