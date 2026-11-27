using System.Text.Json.Serialization;

namespace Tenable.Api.Asm.Models;

/// <summary>One page of ASM sources (<c>GET sources</c>).</summary>
public sealed class SourceList
{
	/// <summary>The sources (<c>searches</c>).</summary>
	[JsonPropertyName("searches")]
	public IReadOnlyList<Source> Sources { get; init; } = [];

	/// <summary>How many sources the inventory has (<c>total</c>).</summary>
	[JsonPropertyName("total")]
	public int? Total { get; init; }
}
