using System.Text.Json.Serialization;

namespace Tenable.Api.Asm.Models;

/// <summary>Adds an IP address or range source (<c>POST source/ip/add</c>).</summary>
public sealed class IpSourceAddRequest
{
	/// <summary>The IP address, CIDR range or dash range (<c>ip</c>).</summary>
	[JsonPropertyName("ip")]
	public required string Ip { get; init; }
}
