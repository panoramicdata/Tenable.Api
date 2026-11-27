using System.Text.Json.Serialization;

namespace Tenable.Api.Asm.Models;

/// <summary>An AWS, Azure or Cloudflare key (integration) of the ASM business.</summary>
public sealed class CloudKey
{
	/// <summary>The key ID (<c>id</c>).</summary>
	[JsonPropertyName("id")]
	public int Id { get; init; }

	/// <summary>The key name (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }
}
