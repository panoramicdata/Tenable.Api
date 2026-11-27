using System.Text.Json.Serialization;
using Tenable.Api.VulnerabilityManagement.Models;

namespace Tenable.Api.WebAppScanning.Models;

/// <summary>The filters of a Web App Scanning findings export.</summary>
/// <remarks>
/// Dates are Unix timestamps in seconds.
/// </remarks>
public sealed class WasFindingsExportFilters
{
	/// <summary>Only these assets (<c>asset_uuid</c>).</summary>
	[JsonPropertyName("asset_uuid")]
	public IReadOnlyList<string>? AssetUuids { get; init; }

	/// <summary>Only the asset with this name (<c>asset_name</c>).</summary>
	[JsonPropertyName("asset_name")]
	public string? AssetName { get; init; }

	/// <summary>Only findings first found since this time (<c>first_found</c>).</summary>
	[JsonPropertyName("first_found")]
	public long? FirstFound { get; init; }

	/// <summary>Only findings last found since this time (<c>last_found</c>).</summary>
	[JsonPropertyName("last_found")]
	public long? LastFound { get; init; }

	/// <summary>Only findings fixed since this time (<c>last_fixed</c>).</summary>
	[JsonPropertyName("last_fixed")]
	public long? LastFixed { get; init; }

	/// <summary>Only findings indexed at this time (<c>indexed_at</c>).</summary>
	[JsonPropertyName("indexed_at")]
	public long? IndexedAt { get; init; }

	/// <summary>Only data since this time (<c>since</c>).</summary>
	[JsonPropertyName("since")]
	public long? Since { get; init; }

	/// <summary>Only these IPv4 addresses (<c>ipv4s</c>).</summary>
	[JsonPropertyName("ipv4s")]
	public IReadOnlyList<string>? Ipv4s { get; init; }

	/// <summary>Only these plugins (<c>plugin_ids</c>).</summary>
	[JsonPropertyName("plugin_ids")]
	public IReadOnlyList<int>? PluginIds { get; init; }

	/// <summary>Only these severities, such as <c>high</c> (<c>severity</c>).</summary>
	[JsonPropertyName("severity")]
	public IReadOnlyList<string>? Severity { get; init; }

	/// <summary>Only these severity modification types (<c>severity_modification_type</c>).</summary>
	[JsonPropertyName("severity_modification_type")]
	public IReadOnlyList<string>? SeverityModificationTypes { get; init; }

	/// <summary>Only these states: <c>OPEN</c>, <c>REOPENED</c> or <c>FIXED</c> (<c>state</c>).</summary>
	[JsonPropertyName("state")]
	public IReadOnlyList<string>? State { get; init; }

	/// <summary>Only these OWASP 2010 chapters (<c>owasp_2010</c>).</summary>
	[JsonPropertyName("owasp_2010")]
	public IReadOnlyList<string>? Owasp2010 { get; init; }

	/// <summary>Only these OWASP 2013 chapters (<c>owasp_2013</c>).</summary>
	[JsonPropertyName("owasp_2013")]
	public IReadOnlyList<string>? Owasp2013 { get; init; }

	/// <summary>Only these OWASP 2017 chapters (<c>owasp_2017</c>).</summary>
	[JsonPropertyName("owasp_2017")]
	public IReadOnlyList<string>? Owasp2017 { get; init; }

	/// <summary>Only these OWASP 2021 chapters (<c>owasp_2021</c>).</summary>
	[JsonPropertyName("owasp_2021")]
	public IReadOnlyList<string>? Owasp2021 { get; init; }

	/// <summary>Only these OWASP API 2019 chapters (<c>owasp_api_2019</c>).</summary>
	[JsonPropertyName("owasp_api_2019")]
	public IReadOnlyList<string>? OwaspApi2019 { get; init; }

	/// <summary>Only these CVSSv4 base scores (<c>cvss4_base_score</c>).</summary>
	[JsonPropertyName("cvss4_base_score")]
	public VulnerabilityExportScoreFilter? Cvss4BaseScore { get; init; }

	/// <summary>Only these EPSS scores (<c>epss_score</c>).</summary>
	[JsonPropertyName("epss_score")]
	public VulnerabilityExportScoreFilter? EpssScore { get; init; }

	/// <summary>Only these VPR scores (<c>vpr_score</c>).</summary>
	[JsonPropertyName("vpr_score")]
	public VulnerabilityExportScoreFilter? VprScore { get; init; }
}
