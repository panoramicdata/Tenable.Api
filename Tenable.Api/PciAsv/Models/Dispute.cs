using System.Text.Json.Serialization;

namespace Tenable.Api.PciAsv.Models;

/// <summary>A dispute of a failure in a PCI attestation.</summary>
public sealed class Dispute
{
	/// <summary>The UUID of the dispute (<c>uuid</c>).</summary>
	[JsonPropertyName("uuid")]
	public Guid? Uuid { get; init; }

	/// <summary>The UUID of the attestation (<c>attestation_uuid</c>).</summary>
	[JsonPropertyName("attestation_uuid")]
	public Guid? AttestationUuid { get; init; }

	/// <summary>The UUID of the customer (<c>customer_uuid</c>).</summary>
	[JsonPropertyName("customer_uuid")]
	public Guid? CustomerUuid { get; init; }

	/// <summary>The name of the dispute (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The status of the dispute, such as <c>passed</c> or <c>in-review</c> (<c>status</c>).</summary>
	[JsonPropertyName("status")]
	public string? Status { get; init; }

	/// <summary>The reason for the dispute, such as <c>false-positive</c> (<c>reason</c>).</summary>
	[JsonPropertyName("reason")]
	public string? Reason { get; init; }

	/// <summary>The explanation for the dispute (<c>explanation</c>).</summary>
	[JsonPropertyName("explanation")]
	public string? Explanation { get; init; }

	/// <summary>A comment about the determination (<c>determination_comment</c>).</summary>
	[JsonPropertyName("determination_comment")]
	public string? DeterminationComment { get; init; }

	/// <summary>The latest comment on the dispute (<c>latest_comment</c>).</summary>
	[JsonPropertyName("latest_comment")]
	public string? LatestComment { get; init; }

	/// <summary>The owner of the dispute (<c>owner</c>).</summary>
	[JsonPropertyName("owner")]
	public string? Owner { get; init; }

	/// <summary>The severity of the plugin (<c>severity</c>).</summary>
	[JsonPropertyName("severity")]
	public int? Severity { get; init; }

	/// <summary>The plugin ID (<c>plugin_id</c>).</summary>
	[JsonPropertyName("plugin_id")]
	public long? PluginId { get; init; }

	/// <summary>The plugin name (<c>plugin_name</c>).</summary>
	[JsonPropertyName("plugin_name")]
	public string? PluginName { get; init; }

	/// <summary>The number of failures in the dispute (<c>failure_count</c>).</summary>
	[JsonPropertyName("failure_count")]
	public int? FailureCount { get; init; }

	/// <summary>Whether the dispute was cloned (<c>cloned</c>).</summary>
	[JsonPropertyName("cloned")]
	public bool? Cloned { get; init; }

	/// <summary>When the scan ended (<c>scan_date</c>).</summary>
	[JsonPropertyName("scan_date")]
	public DateTimeOffset? ScanDate { get; init; }

	/// <summary>When the dispute was created (<c>created_at</c>).</summary>
	[JsonPropertyName("created_at")]
	public DateTimeOffset? CreatedAt { get; init; }

	/// <summary>Who created the dispute (<c>created_by</c>).</summary>
	[JsonPropertyName("created_by")]
	public string? CreatedBy { get; init; }

	/// <summary>When the dispute was last updated (<c>updated_at</c>).</summary>
	[JsonPropertyName("updated_at")]
	public DateTimeOffset? UpdatedAt { get; init; }

	/// <summary>Who last updated the dispute (<c>updated_by</c>).</summary>
	[JsonPropertyName("updated_by")]
	public string? UpdatedBy { get; init; }
}
