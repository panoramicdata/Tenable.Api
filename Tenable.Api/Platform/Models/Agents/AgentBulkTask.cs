using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Agents;

/// <summary>An asynchronous bulk agent task and its progress.</summary>
public sealed class AgentBulkTask
{
	/// <summary>The task UUID (<c>task_id</c>), for checking its status.</summary>
	[JsonPropertyName("task_id")]
	public string? TaskId { get; init; }

	/// <summary>The UUID of the container (<c>container_uuid</c>).</summary>
	[JsonPropertyName("container_uuid")]
	public string? ContainerUuid { get; init; }

	/// <summary>The task status (<c>status</c>), such as <c>RUNNING</c> or <c>COMPLETED</c>.</summary>
	[JsonPropertyName("status")]
	public string? Status { get; init; }

	/// <summary>A progress message (<c>message</c>), such as <c>3 items completed, 0 failed.</c>.</summary>
	[JsonPropertyName("message")]
	public string? Message { get; init; }

	/// <summary>When the task started, in Unix milliseconds (<c>start_time</c>).</summary>
	[JsonPropertyName("start_time")]
	public long? StartTime { get; init; }

	/// <summary>When the task ended, in Unix milliseconds (<c>end_time</c>); absent while it runs.</summary>
	[JsonPropertyName("end_time")]
	public long? EndTime { get; init; }

	/// <summary>When the task last reported progress, in Unix milliseconds (<c>last_update_time</c>).</summary>
	[JsonPropertyName("last_update_time")]
	public long? LastUpdateTime { get; init; }

	/// <summary>How many agents the task acts on (<c>total_work_units</c>).</summary>
	[JsonPropertyName("total_work_units")]
	public int? TotalWorkUnits { get; init; }

	/// <summary>How many agents are done (<c>total_work_units_completed</c>).</summary>
	[JsonPropertyName("total_work_units_completed")]
	public int? TotalWorkUnitsCompleted { get; init; }

	/// <summary>How much of the task is done, as a percentage (<c>completion_percentage</c>).</summary>
	[JsonPropertyName("completion_percentage")]
	public int? CompletionPercentage { get; init; }
}
