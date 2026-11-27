using System.Text.Json.Serialization;

namespace Tenable.Api.ExposureManagement.Models;

/// <summary>The status of an inventory export.</summary>
public sealed class InventoryExportStatus
{
	/// <summary>The UUID of the export (<c>export_id</c>).</summary>
	[JsonPropertyName("export_id")]
	public Guid? ExportId { get; init; }

	/// <summary>The status: <c>QUEUED</c>, <c>PROCESSING</c>, <c>FINISHED</c> or <c>ERROR</c> (<c>status</c>).</summary>
	[JsonPropertyName("status")]
	public string? Status { get; init; }

	/// <summary>When the export was requested (<c>submitted_at</c>).</summary>
	[JsonPropertyName("submitted_at")]
	public DateTimeOffset? SubmittedAt { get; init; }

	/// <summary>When the status last changed (<c>last_refreshed_at</c>).</summary>
	[JsonPropertyName("last_refreshed_at")]
	public DateTimeOffset? LastRefreshedAt { get; init; }

	/// <summary>The chunks ready to download (<c>chunks_available</c>).</summary>
	[JsonPropertyName("chunks_available")]
	public IReadOnlyList<int> ChunksAvailable { get; init; } = [];
}
