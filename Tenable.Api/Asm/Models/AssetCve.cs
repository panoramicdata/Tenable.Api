using System.Text.Json.Serialization;

namespace Tenable.Api.Asm.Models;

/// <summary>A CVE that applies to an ASM asset, with its CVSSv3 score.</summary>
public sealed class AssetCve
{
	/// <summary>The CVE ID (<c>cve</c>).</summary>
	[JsonPropertyName("cve")]
	public string? Cve { get; init; }

	/// <summary>The CVSSv3 score (<c>cvss3_score</c>).</summary>
	[JsonPropertyName("cvss3_score")]
	public double? Cvss3Score { get; init; }
}
