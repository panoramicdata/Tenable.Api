using System.Text.Json.Serialization;

namespace Tenable.Api.Asm.Models;

/// <summary>The zones a Cloudflare key can read (<c>GET business/cloudflare-keys/{id}/zones</c>).</summary>
public sealed class CloudflareZoneList
{
	/// <summary>The zones (<c>zones</c>).</summary>
	[JsonPropertyName("zones")]
	public IReadOnlyList<CloudflareZone> Zones { get; init; } = [];
}
