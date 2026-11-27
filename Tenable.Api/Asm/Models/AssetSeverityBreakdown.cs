using System.Text.Json.Serialization;

namespace Tenable.Api.Asm.Models;

/// <summary>Why an ASM asset has its severity ranking (<c>GET asset/{id}/severity-breakdown</c>).</summary>
public sealed class AssetSeverityBreakdown
{
	/// <summary>The severity ranking (<c>severity_ranking</c>).</summary>
	[JsonPropertyName("severity_ranking")]
	public AsmSeverityRanking? SeverityRanking { get; init; }

	/// <summary>The criteria that set the ranking, by name, with their descriptions (<c>severity_breakdown</c>).</summary>
	[JsonPropertyName("severity_breakdown")]
	public IReadOnlyDictionary<string, string> Criteria { get; init; } = new Dictionary<string, string>();

	/// <summary>The CVE with the highest CVSSv3 score (<c>highest_cve</c>).</summary>
	[JsonPropertyName("highest_cve")]
	public AssetCve? HighestCve { get; init; }
}
