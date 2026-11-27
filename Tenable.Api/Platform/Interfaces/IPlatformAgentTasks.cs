using Refit;
using Tenable.Api.Platform.Models.Agents;

namespace Tenable.Api.Platform.Interfaces;

/// <summary>
/// Asynchronous bulk agent tasks: group membership, networks, profiles, instructions and unlinking for many agents at once
/// (<c>scanners/null/agents/_bulk</c>, <c>scanners/null/agent-groups/{group_id}/agents/_bulk</c>).
/// </summary>
/// <remarks>
/// Requires the Scan Manager [40] user role (or the matching <c>VM.VM_SENSOR.VM_AGENT</c> privilege where Tenable allows it).
/// Each task returns at once; check its progress with <see cref="GetTaskAsync"/> or <see cref="GetGroupTaskAsync"/>. The
/// definition types the group ID as text (ID or UUID) for <see cref="AddToGroupAsync"/> and as a number elsewhere; the
/// parameters follow it.
/// </remarks>
public interface IPlatformAgentTasks
{
	/// <summary>Gets the status of a bulk task on an agent group (<c>GET scanners/null/agent-groups/{group_id}/agents/_bulk/{task_uuid}</c>).</summary>
	/// <param name="groupId">The group ID.</param>
	/// <param name="taskUuid">The task UUID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The task.</returns>
	[Get("scanners/null/agent-groups/{groupId}/agents/_bulk/{taskUuid}")]
	Task<AgentBulkTask> GetGroupTaskAsync(int groupId, string taskUuid, CancellationToken cancellationToken);

	/// <summary>Starts a task adding agents to a group (<c>POST scanners/null/agent-groups/{group_id}/agents/_bulk/add</c>).</summary>
	/// <param name="groupId">The group ID or UUID.</param>
	/// <param name="request">The agents.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The started task.</returns>
	[Post("scanners/null/agent-groups/{groupId}/agents/_bulk/add")]
	Task<AgentBulkTask> AddToGroupAsync(string groupId, [Body] AgentBulkRequest request, CancellationToken cancellationToken);

	/// <summary>Starts a task sending an instruction to agents of a group (<c>POST scanners/null/agent-groups/{group_id}/agents/_bulk/directive</c>).</summary>
	/// <param name="groupId">The group ID.</param>
	/// <param name="request">The agents and the instruction.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The started task.</returns>
	[Post("scanners/null/agent-groups/{groupId}/agents/_bulk/directive")]
	Task<AgentBulkTask> SendGroupDirectiveAsync(int groupId, [Body] AgentDirectiveBulkRequest request, CancellationToken cancellationToken);

	/// <summary>Starts a task removing agents from a group (<c>POST scanners/null/agent-groups/{group_id}/agents/_bulk/remove</c>).</summary>
	/// <param name="groupId">The group ID.</param>
	/// <param name="request">The agents.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The started task.</returns>
	[Post("scanners/null/agent-groups/{groupId}/agents/_bulk/remove")]
	Task<AgentBulkTask> RemoveFromGroupAsync(int groupId, [Body] AgentBulkRequest request, CancellationToken cancellationToken);

	/// <summary>Gets the status of a bulk agent task (<c>GET scanners/null/agents/_bulk/{task_uuid}</c>).</summary>
	/// <param name="taskUuid">The task UUID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The task.</returns>
	[Get("scanners/null/agents/_bulk/{taskUuid}")]
	Task<AgentBulkTask> GetTaskAsync(string taskUuid, CancellationToken cancellationToken);

	/// <summary>Starts a task adding agents to a custom network (<c>POST scanners/null/agents/_bulk/addToNetwork</c>).</summary>
	/// <param name="request">The agents and the network.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The started task.</returns>
	[Post("scanners/null/agents/_bulk/addToNetwork")]
	Task<AgentBulkTask> AddToNetworkAsync([Body] AgentNetworkBulkRequest request, CancellationToken cancellationToken);

	/// <summary>Starts a task assigning agents to a profile, or removing them from theirs (<c>POST scanners/null/agents/_bulk/assignToProfile</c>).</summary>
	/// <param name="request">The agents, and the profile or none.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The started task.</returns>
	[Post("scanners/null/agents/_bulk/assignToProfile")]
	Task<AgentBulkTask> AssignToProfileAsync([Body] AgentProfileBulkRequest request, CancellationToken cancellationToken);

	/// <summary>Starts a task sending an instruction to agents (<c>POST scanners/null/agents/_bulk/directive</c>).</summary>
	/// <param name="request">The agents and the instruction.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The started task.</returns>
	[Post("scanners/null/agents/_bulk/directive")]
	Task<AgentBulkTask> SendDirectiveAsync([Body] AgentDirectiveBulkRequest request, CancellationToken cancellationToken);

	/// <summary>
	/// Starts a task removing agents from a custom network, which moves them to the default network
	/// (<c>POST scanners/null/agents/_bulk/removeFromNetwork</c>).
	/// </summary>
	/// <param name="request">The agents and the network.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The started task.</returns>
	[Post("scanners/null/agents/_bulk/removeFromNetwork")]
	Task<AgentBulkTask> RemoveFromNetworkAsync([Body] AgentNetworkBulkRequest request, CancellationToken cancellationToken);

	/// <summary>Starts a task unlinking agents (<c>POST scanners/null/agents/_bulk/unlink</c>).</summary>
	/// <param name="request">The agents.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The started task.</returns>
	/// <remarks>
	/// Under a custom role only agents in groups where the caller can manage are unlinked; others are dropped silently, and a
	/// request that names none of them and sets no criteria is answered with 403.
	/// </remarks>
	[Post("scanners/null/agents/_bulk/unlink")]
	Task<AgentBulkTask> UnlinkAsync([Body] AgentBulkRequest request, CancellationToken cancellationToken);
}
