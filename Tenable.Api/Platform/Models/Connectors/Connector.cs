using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Connectors;

/// <summary>A cloud connector, which imports assets from an AWS, Azure or GCP account.</summary>
public sealed class Connector : ConnectorBase
{
	/// <summary>The connector ID (<c>id</c>).</summary>
	[JsonPropertyName("id")]
	public string? Id { get; init; }

	/// <summary>The connector name (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>
	/// The connector type (<c>type</c>): <c>aws</c>, <c>aws_keyless</c>, <c>aws_fa</c>, <c>azure</c>, <c>azure_fa</c>,
	/// <c>gcp</c> or <c>gcp_keyless</c>.
	/// </summary>
	[JsonPropertyName("type")]
	public string? Type { get; init; }

	/// <summary>The connector type as displayed (<c>human_type</c>), such as <c>AWS</c>.</summary>
	[JsonPropertyName("human_type")]
	public string? HumanType { get; init; }

	/// <summary>What the connector imports (<c>data_type</c>), such as <c>assets</c>.</summary>
	[JsonPropertyName("data_type")]
	public string? DataType { get; init; }

	/// <summary>The connector status (<c>status</c>), such as <c>Scheduled</c> or <c>Saved</c>.</summary>
	[JsonPropertyName("status")]
	public string? Status { get; init; }

	/// <summary>The status detail (<c>status_message</c>).</summary>
	[JsonPropertyName("status_message")]
	public string? StatusMessage { get; init; }

	/// <summary>Whether it is a Frictionless Assessment connector (<c>is_fa</c>).</summary>
	[JsonPropertyName("is_fa")]
	public bool? IsFa { get; init; }

	/// <summary>Whether the connector is on (<c>enabled</c>).</summary>
	[JsonPropertyName("enabled")]
	public bool? Enabled { get; init; }

	/// <summary>Whether the connector's credentials have expired (<c>expired</c>).</summary>
	[JsonPropertyName("expired")]
	public bool? Expired { get; init; }

	/// <summary>When the credentials expired (<c>expired_on</c>).</summary>
	[JsonPropertyName("expired_on")]
	public DateTimeOffset? ExpiredOn { get; init; }

	/// <summary>Whether imports only read changes (<c>incremental_mode</c>).</summary>
	[JsonPropertyName("incremental_mode")]
	public bool? IncrementalMode { get; init; }

	/// <summary>The container (<c>container_uuid</c>).</summary>
	[JsonPropertyName("container_uuid")]
	public string? ContainerUuid { get; init; }

	/// <summary>When the connector was created (<c>date_created</c>).</summary>
	[JsonPropertyName("date_created")]
	public DateTimeOffset? DateCreated { get; init; }

	/// <summary>When the connector was last changed (<c>date_modified</c>).</summary>
	[JsonPropertyName("date_modified")]
	public DateTimeOffset? DateModified { get; init; }

	/// <summary>When the connector last synchronised (<c>last_sync_time</c>).</summary>
	[JsonPropertyName("last_sync_time")]
	public DateTimeOffset? LastSyncTime { get; init; }

	/// <summary>When the connector last ran (<c>last_run</c>).</summary>
	[JsonPropertyName("last_run")]
	public DateTimeOffset? LastRun { get; init; }

	/// <summary>When the connector's last-seen times were last updated (<c>last_seen_updated</c>).</summary>
	[JsonPropertyName("last_seen_updated")]
	public DateTimeOffset? LastSeenUpdated { get; init; }

	/// <summary>The full import schedule (<c>schedule_full</c>).</summary>
	[JsonPropertyName("schedule_full")]
	public ConnectorSchedule? ScheduleFull { get; init; }
}
