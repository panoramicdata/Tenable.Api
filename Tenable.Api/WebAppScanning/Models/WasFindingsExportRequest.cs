using System.Text.Json.Serialization;

namespace Tenable.Api.WebAppScanning.Models;

/// <summary>The Web App Scanning findings to export (<c>POST was/v1/export/vulns</c>).</summary>
public sealed class WasFindingsExportRequest
{
	/// <summary>The number of assets per chunk (<c>num_assets</c>).</summary>
	[JsonPropertyName("num_assets")]
	public int? NumAssets { get; init; }

	/// <summary>Whether to include unlicensed assets (<c>include_unlicensed</c>).</summary>
	[JsonPropertyName("include_unlicensed")]
	public bool? IncludeUnlicensed { get; init; }

	/// <summary>The properties to export; all when omitted (<c>properties</c>).</summary>
	[JsonPropertyName("properties")]
	public IReadOnlyList<string>? Properties { get; init; }

	/// <summary>The filters (<c>filters</c>).</summary>
	[JsonPropertyName("filters")]
	public WasFindingsExportFilters? Filters { get; init; }
}
