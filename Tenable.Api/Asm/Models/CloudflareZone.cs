using System.Text.Json.Serialization;

namespace Tenable.Api.Asm.Models;

/// <summary>A Cloudflare zone and the ASM source it feeds.</summary>
public sealed class CloudflareZone
{
	/// <summary>The zone name (<c>zone</c>).</summary>
	[JsonPropertyName("zone")]
	public string? Zone { get; init; }

	/// <summary>The ASM source of the zone (<c>source_id</c>).</summary>
	[JsonPropertyName("source_id")]
	public int? SourceId { get; init; }
}
