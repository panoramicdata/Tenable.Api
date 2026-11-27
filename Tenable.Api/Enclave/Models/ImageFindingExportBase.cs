using System.Text.Json.Serialization;

namespace Tenable.Api.Enclave.Models;

/// <summary>The fields of an image export row that name a vulnerability (plugin) found in a package.</summary>
public abstract class ImageFindingExportBase : ImagePackageExportBase
{
	/// <summary>The plugin ID (<c>plugin_id</c>).</summary>
	[JsonPropertyName("plugin_id")]
	public long? PluginId { get; init; }

	/// <summary>The plugin name (<c>script_name</c>).</summary>
	[JsonPropertyName("script_name")]
	public string? ScriptName { get; init; }

	/// <summary>The risk factor (<c>risk_factor</c>).</summary>
	[JsonPropertyName("risk_factor")]
	public string? RiskFactor { get; init; }

	/// <summary>The CVSSv3 base score (<c>cvss3_base_score</c>).</summary>
	[JsonPropertyName("cvss3_base_score")]
	public double? Cvss3BaseScore { get; init; }

	/// <summary>The Vulnerability Priority Rating (<c>vpr_tvs</c>).</summary>
	[JsonPropertyName("vpr_tvs")]
	public double? VprTvs { get; init; }
}
