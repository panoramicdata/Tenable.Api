using System.Text.Json.Serialization;

namespace Tenable.Api.ExposureManagement.Models;

/// <summary>The log of one connector sync.</summary>
public sealed class ConnectorSyncLog
{
	/// <summary>The UUID of the sync (<c>sync_uuid</c>).</summary>
	[JsonPropertyName("sync_uuid")]
	public Guid? SyncUuid { get; init; }

	/// <summary>The ID of the connector (<c>connector_id</c>).</summary>
	[JsonPropertyName("connector_id")]
	public int? ConnectorId { get; init; }

	/// <summary>The outcome (<c>status</c>).</summary>
	[JsonPropertyName("status")]
	public ConnectorSyncStatus? Status { get; init; }

	/// <summary>The type of sync, <c>FULL</c> or <c>DELTA</c> (<c>type</c>).</summary>
	[JsonPropertyName("type")]
	public string? Type { get; init; }

	/// <summary>Why the sync started, such as <c>SCHEDULE</c> (<c>trigger_reason</c>).</summary>
	[JsonPropertyName("trigger_reason")]
	public string? TriggerReason { get; init; }

	/// <summary>When the sync ran and how long it took (<c>sync_timestamp</c>).</summary>
	[JsonPropertyName("sync_timestamp")]
	public ConnectorSyncTimestamp? SyncTimestamp { get; init; }

	/// <summary>The stages of the sync (<c>sync_stages_info</c>).</summary>
	[JsonPropertyName("sync_stages_info")]
	public IReadOnlyList<ConnectorSyncStage> Stages { get; init; } = [];

	/// <summary>The log entries (<c>sync_logs</c>).</summary>
	[JsonPropertyName("sync_logs")]
	public IReadOnlyList<ConnectorSyncLogEntry> Logs { get; init; } = [];
}
