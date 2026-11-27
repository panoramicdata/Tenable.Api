using System.Text.Json.Serialization;

namespace Tenable.Api.Asm.Models;

/// <summary>One event in the history of an ASM asset.</summary>
public sealed class AssetEvent
{
	/// <summary>When it happened (<c>date</c>).</summary>
	[JsonPropertyName("date")]
	public DateTimeOffset? Date { get; init; }

	/// <summary>What happened (<c>event</c>).</summary>
	[JsonPropertyName("event")]
	public string? Event { get; init; }
}
