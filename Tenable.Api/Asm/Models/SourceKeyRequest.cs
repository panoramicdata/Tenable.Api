using System.Text.Json.Serialization;

namespace Tenable.Api.Asm.Models;

/// <summary>Adds sources from a cloud key of the ASM business (<c>POST source/azure/add</c>, <c>POST sources/cloudflare/add</c>).</summary>
public class SourceKeyRequest
{
	/// <summary>The cloud key ID (<c>key_id</c>).</summary>
	[JsonPropertyName("key_id")]
	public required long KeyId { get; init; }
}
