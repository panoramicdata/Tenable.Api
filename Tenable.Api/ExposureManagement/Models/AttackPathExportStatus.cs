using System.Text.Json.Serialization;

namespace Tenable.Api.ExposureManagement.Models;

/// <summary>The status of an attack path, attack technique or MITRE heatmap export.</summary>
public sealed class AttackPathExportStatus
{
	/// <summary>The UUID of the export (<c>export_id</c>).</summary>
	[JsonPropertyName("export_id")]
	public Guid? ExportId { get; init; }

	/// <summary>The status: <c>QUEUED</c>, <c>PROCESSING</c>, <c>FINISHED</c>, <c>ERROR</c> or <c>CANCELLED</c> (<c>status</c>).</summary>
	[JsonPropertyName("status")]
	public string? Status { get; init; }

	/// <summary>When the export was requested (<c>submitted_at</c>).</summary>
	[JsonPropertyName("submitted_at")]
	public DateTimeOffset? SubmittedAt { get; init; }

	/// <summary>When the status was last updated (<c>last_refreshed_at</c>).</summary>
	[JsonPropertyName("last_refreshed_at")]
	public DateTimeOffset? LastRefreshedAt { get; init; }
}
