using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.SensorProfiles;

/// <summary>
/// The background task that deletes a sensor profile and moves its sensors to the default profile: a task
/// (<see cref="TaskId"/>, <see cref="Status"/>) for agent profiles, a request (<see cref="RequestStatusId"/>) for scanner
/// profiles.
/// </summary>
public sealed class SensorProfileDeleteResult
{
	/// <summary>The task ID (<c>task_id</c>), for an agent profile.</summary>
	[JsonPropertyName("task_id")]
	public string? TaskId { get; init; }

	/// <summary>The container (<c>container_uuid</c>), for an agent profile.</summary>
	[JsonPropertyName("container_uuid")]
	public string? ContainerUuid { get; init; }

	/// <summary>
	/// The task status (<c>status</c>): <c>NEW</c>, <c>RUNNING</c>, <c>COMPLETED</c>, <c>FAILED</c> or <c>STALE</c>.
	/// </summary>
	[JsonPropertyName("status")]
	public string? Status { get; init; }

	/// <summary>Tenable's message (<c>message</c>).</summary>
	[JsonPropertyName("message")]
	public string? Message { get; init; }

	/// <summary>
	/// The ID to follow a scanner profile's deletion by, with
	/// <see cref="Interfaces.IPlatformScannerProfiles.GetRequestStatusAsync"/> (<c>request_status_id</c>).
	/// </summary>
	[JsonPropertyName("request_status_id")]
	public string? RequestStatusId { get; init; }
}
