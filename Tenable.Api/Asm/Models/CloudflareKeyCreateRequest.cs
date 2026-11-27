using System.Text.Json.Serialization;

namespace Tenable.Api.Asm.Models;

/// <summary>Creates a Cloudflare key (<c>POST business/cloudflare-keys</c>).</summary>
public sealed class CloudflareKeyCreateRequest : CloudKeyRequest
{
	/// <summary>The Cloudflare API key (<c>api_key</c>).</summary>
	[JsonPropertyName("api_key")]
	public required string ApiKey { get; init; }
}
