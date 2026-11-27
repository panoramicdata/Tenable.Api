using System.Text.Json.Serialization;

namespace Tenable.Api.Asm.Models;

/// <summary>Adds one Cloudflare zone as a source (<c>POST source/cloudflare/add</c>).</summary>
public sealed class CloudflareSourceAddRequest : SourceKeyRequest
{
	/// <summary>The zone (<c>zone</c>).</summary>
	[JsonPropertyName("zone")]
	public required string Zone { get; init; }
}
