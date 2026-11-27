using System.Text.Json.Serialization;

namespace Tenable.Api.ExposureManagement.Models;

/// <summary>An inventory export job.</summary>
public sealed class InventoryExportJob
{
	/// <summary>The UUID of the export (<c>export_id</c>).</summary>
	[JsonPropertyName("export_id")]
	public Guid? ExportId { get; init; }

	/// <summary><c>assets</c> or <c>findings</c> (<c>export_type</c>).</summary>
	[JsonPropertyName("export_type")]
	public string? ExportType { get; init; }

	/// <summary>The status: <c>QUEUED</c>, <c>PROCESSING</c>, <c>FINISHED</c> or <c>ERROR</c> (<c>status</c>).</summary>
	[JsonPropertyName("status")]
	public string? Status { get; init; }

	/// <summary>When the export was requested (<c>submitted_at</c>).</summary>
	[JsonPropertyName("submitted_at")]
	public DateTimeOffset? SubmittedAt { get; init; }

	/// <summary>When the status last changed (<c>last_refreshed_at</c>).</summary>
	[JsonPropertyName("last_refreshed_at")]
	public DateTimeOffset? LastRefreshedAt { get; init; }
}
