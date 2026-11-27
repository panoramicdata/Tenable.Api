using System.Text.Json.Serialization;

namespace Tenable.Api.PciAsv.Models;

/// <summary>A failure in a PCI attestation that has not been disputed.</summary>
public sealed class UndisputedFailure
{
	/// <summary>The UUID of the failure (<c>uuid</c>).</summary>
	[JsonPropertyName("uuid")]
	public Guid? Uuid { get; init; }

	/// <summary>The UUID of the attestation (<c>attestation_uuid</c>).</summary>
	[JsonPropertyName("attestation_uuid")]
	public Guid? AttestationUuid { get; init; }

	/// <summary>The severity of the plugin (<c>severity</c>).</summary>
	[JsonPropertyName("severity")]
	public int? Severity { get; init; }

	/// <summary>The plugin ID (<c>plugin_id</c>).</summary>
	[JsonPropertyName("plugin_id")]
	public long? PluginId { get; init; }

	/// <summary>The plugin name (<c>plugin_name</c>).</summary>
	[JsonPropertyName("plugin_name")]
	public string? PluginName { get; init; }

	/// <summary>The CVSS base score (<c>cvss_score</c>).</summary>
	[JsonPropertyName("cvss_score")]
	public double? CvssScore { get; init; }

	/// <summary>The IP address of the asset (<c>address</c>).</summary>
	[JsonPropertyName("address")]
	public string? Address { get; init; }

	/// <summary>The name of the asset (<c>asset_name</c>).</summary>
	[JsonPropertyName("asset_name")]
	public string? AssetName { get; init; }

	/// <summary>The port the plugin detected the failure on (<c>port</c>).</summary>
	[JsonPropertyName("port")]
	public int? Port { get; init; }

	/// <summary>The protocol, such as <c>tcp</c> (<c>protocol</c>).</summary>
	[JsonPropertyName("protocol")]
	public string? Protocol { get; init; }

	/// <summary>Whether the failure is a duplicate (<c>duplicate</c>).</summary>
	[JsonPropertyName("duplicate")]
	public bool? Duplicate { get; init; }

	/// <summary>How the failure was re-ranked, such as <c>not-reranked</c> (<c>rerank_type</c>).</summary>
	[JsonPropertyName("rerank_type")]
	public string? RerankType { get; init; }

	/// <summary>The UUID of the scan (<c>scan_uuid</c>).</summary>
	[JsonPropertyName("scan_uuid")]
	public Guid? ScanUuid { get; init; }

	/// <summary>The name of the scan (<c>scan_name</c>).</summary>
	[JsonPropertyName("scan_name")]
	public string? ScanName { get; init; }

	/// <summary>When the scan ended (<c>scan_date</c>).</summary>
	[JsonPropertyName("scan_date")]
	public DateTimeOffset? ScanDate { get; init; }
}
