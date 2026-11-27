using System.Text.Json.Serialization;

namespace Tenable.Api.Mssp.Models;

/// <summary>The scan counts of one child container.</summary>
/// <remarks>
/// Tenable's definition leaves these objects undocumented; the properties follow its example.
/// </remarks>
public sealed class ChildScanResults
{
	/// <summary>The UUID of the child container (<c>child_container_uuid</c>).</summary>
	[JsonPropertyName("child_container_uuid")]
	public Guid? ChildContainerUuid { get; init; }

	/// <summary>The name of the child container (<c>child_container_name</c>).</summary>
	[JsonPropertyName("child_container_name")]
	public string? ChildContainerName { get; init; }

	/// <summary>When the container was created (<c>created_date</c>).</summary>
	[JsonPropertyName("created_date")]
	public DateTimeOffset? CreatedDate { get; init; }

	/// <summary>When the container was last modified (<c>modified_date</c>).</summary>
	[JsonPropertyName("modified_date")]
	public DateTimeOffset? ModifiedDate { get; init; }

	/// <summary>The scan counts by period (<c>scan_status_count</c>).</summary>
	[JsonPropertyName("scan_status_count")]
	public ScanStatusPeriods? ScanStatusCount { get; init; }
}
