using System.Text.Json.Serialization;

namespace Tenable.Api.PciAsv.Models;

/// <summary>A PCI ASV attestation.</summary>
public sealed class Attestation
{
	/// <summary>The UUID of the attestation (<c>uuid</c>).</summary>
	[JsonPropertyName("uuid")]
	public Guid? Uuid { get; init; }

	/// <summary>The name of the PCI scan (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The status of the attestation, such as <c>needs-work</c> (<c>status</c>).</summary>
	[JsonPropertyName("status")]
	public string? Status { get; init; }

	/// <summary>The owner of the attestation (<c>owner</c>).</summary>
	[JsonPropertyName("owner")]
	public string? Owner { get; init; }

	/// <summary>The name of the company (<c>company</c>).</summary>
	[JsonPropertyName("company")]
	public string? Company { get; init; }

	/// <summary>The latest comment on the attestation (<c>latest_comment</c>).</summary>
	[JsonPropertyName("latest_comment")]
	public string? LatestComment { get; init; }

	/// <summary>The username or email address of the assessor (<c>assessor</c>).</summary>
	[JsonPropertyName("assessor")]
	public string? Assessor { get; init; }

	/// <summary>The UUID of the customer (typed as an integer in Tenable's definition, a UUID in its example) (<c>customer_uuid</c>).</summary>
	[JsonPropertyName("customer_uuid")]
	public string? CustomerUuid { get; init; }

	/// <summary>The UUID of the PCI scan (the cardholder data environment) (<c>cde.uuid</c>).</summary>
	[JsonPropertyName("cde.uuid")]
	public Guid? CdeUuid { get; init; }

	/// <summary>When the scan was submitted for attestation (<c>submitted_at</c>).</summary>
	[JsonPropertyName("submitted_at")]
	public DateTimeOffset? SubmittedAt { get; init; }

	/// <summary>When the scan completed (<c>scan_completion_date</c>).</summary>
	[JsonPropertyName("scan_completion_date")]
	public DateTimeOffset? ScanCompletionDate { get; init; }

	/// <summary>When the scan expires (<c>scan_expiration_date</c>).</summary>
	[JsonPropertyName("scan_expiration_date")]
	public DateTimeOffset? ScanExpirationDate { get; init; }

	/// <summary>When the attestation was created (<c>created_at</c>).</summary>
	[JsonPropertyName("created_at")]
	public DateTimeOffset? CreatedAt { get; init; }

	/// <summary>Who created the attestation (<c>created_by</c>).</summary>
	[JsonPropertyName("created_by")]
	public string? CreatedBy { get; init; }

	/// <summary>When the attestation was last updated (<c>updated_at</c>).</summary>
	[JsonPropertyName("updated_at")]
	public DateTimeOffset? UpdatedAt { get; init; }

	/// <summary>Who last updated the attestation (<c>updated_by</c>).</summary>
	[JsonPropertyName("updated_by")]
	public string? UpdatedBy { get; init; }

	/// <summary>The number of assets (<c>asset_count</c>).</summary>
	[JsonPropertyName("asset_count")]
	public long? AssetCount { get; init; }

	/// <summary>The number of excluded assets (<c>excluded_asset_count</c>).</summary>
	[JsonPropertyName("excluded_asset_count")]
	public long? ExcludedAssetCount { get; init; }

	/// <summary>The number of failures (<c>failure_count</c>).</summary>
	[JsonPropertyName("failure_count")]
	public long? FailureCount { get; init; }

	/// <summary>The number of undisputed failures (<c>undisputed_failure_count</c>).</summary>
	[JsonPropertyName("undisputed_failure_count")]
	public long? UndisputedFailureCount { get; init; }

	/// <summary>The number of disputes (<c>dispute_count</c>).</summary>
	[JsonPropertyName("dispute_count")]
	public long? DisputeCount { get; init; }

	/// <summary>The number of passed disputes (<c>passed_dispute_count</c>).</summary>
	[JsonPropertyName("passed_dispute_count")]
	public long? PassedDisputeCount { get; init; }

	/// <summary>The number of failed disputes (<c>failed_dispute_count</c>).</summary>
	[JsonPropertyName("failed_dispute_count")]
	public long? FailedDisputeCount { get; init; }

	/// <summary>The number of undetermined disputes (<c>undetermined_dispute_count</c>).</summary>
	[JsonPropertyName("undetermined_dispute_count")]
	public long? UndeterminedDisputeCount { get; init; }

	/// <summary>The number of internal notes (<c>attestation_internal_notes_count</c>).</summary>
	[JsonPropertyName("attestation_internal_notes_count")]
	public int? InternalNotesCount { get; init; }

	/// <summary>The contact details of the attestation's owner (<c>contact</c>).</summary>
	[JsonPropertyName("contact")]
	public AttestationContact? Contact { get; init; }
}
