using System.Text.Json.Serialization;

namespace Tenable.Api.Asm.Models;

/// <summary>Asset counts of an ASM inventory or filter.</summary>
public sealed class AssetStats
{
	/// <summary>How many domains (<c>domaincount</c>).</summary>
	[JsonPropertyName("domaincount")]
	public long? DomainCount { get; init; }

	/// <summary>How many subdomains (<c>subdomaincount</c>).</summary>
	[JsonPropertyName("subdomaincount")]
	public long? SubdomainCount { get; init; }

	/// <summary>How many assets in all (<c>total</c>).</summary>
	[JsonPropertyName("total")]
	public long? Total { get; init; }

	/// <summary>How many hosts (<c>hostcount</c>).</summary>
	[JsonPropertyName("hostcount")]
	public long? HostCount { get; init; }

	/// <summary>How many IP addresses (<c>ipcount</c>).</summary>
	[JsonPropertyName("ipcount")]
	public long? IpCount { get; init; }
}
