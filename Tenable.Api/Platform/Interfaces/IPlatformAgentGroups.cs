using Refit;
using Tenable.Api.Platform.Models.Agents;

namespace Tenable.Api.Platform.Interfaces;

/// <summary>Agent groups and their members (<c>scanners/null/agent-groups</c>).</summary>
/// <remarks>
/// Requires the Scan Manager [40] user role or the matching <c>VM.VM_SENSOR.AGENT_GROUP</c> privilege (adding and
/// removing agents: <c>VM.VM_SENSOR.VM_AGENT.EDIT</c>). The definition types the group ID as text (ID or UUID) for
/// <see cref="GetAsync"/> and as a number elsewhere; the parameters follow it.
/// </remarks>
public interface IPlatformAgentGroups
{
	/// <summary>Lists the agent groups (<c>GET scanners/null/agent-groups</c>).</summary>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The groups.</returns>
	[Get("scanners/null/agent-groups")]
	Task<AgentGroupList> ListAsync(CancellationToken cancellationToken);

	/// <summary>Creates an agent group (<c>POST scanners/null/agent-groups</c>).</summary>
	/// <param name="request">The group name.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The created group.</returns>
	[Post("scanners/null/agent-groups")]
	Task<AgentGroup> CreateAsync([Body] AgentGroupRequest request, CancellationToken cancellationToken);

	/// <summary>Gets an agent group with its agents (<c>GET scanners/null/agent-groups/{group_id}</c>).</summary>
	/// <param name="groupId">The group ID or UUID.</param>
	/// <param name="options">Filters, wildcard search, paging and sort of the agents, or <see langword="null"/> for the first 50.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The group.</returns>
	[Get("scanners/null/agent-groups/{groupId}")]
	Task<AgentGroup> GetAsync(string groupId, [Query] AgentListOptions? options, CancellationToken cancellationToken);

	/// <summary>Renames an agent group (<c>PUT scanners/null/agent-groups/{group_id}</c>).</summary>
	/// <param name="groupId">The group ID.</param>
	/// <param name="request">The new name.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The renamed group, in a <c>groups</c> list.</returns>
	/// <remarks>
	/// The definition gives no response schema; the model follows Tenable's example, a <c>groups</c> list whose items add
	/// <see cref="Models.Agents.AgentGroup.Created"/>, <see cref="Models.Agents.AgentGroup.Modified"/> and the other rename-only fields.
	/// </remarks>
	[Put("scanners/null/agent-groups/{groupId}")]
	Task<AgentGroupList> RenameAsync(int groupId, [Body] AgentGroupRequest request, CancellationToken cancellationToken);

	/// <summary>Deletes an agent group (<c>DELETE scanners/null/agent-groups/{group_id}</c>).</summary>
	/// <param name="groupId">The group ID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A task that completes when the group is deleted.</returns>
	[Delete("scanners/null/agent-groups/{groupId}")]
	Task DeleteAsync(int groupId, CancellationToken cancellationToken);

	/// <summary>Adds an agent to a group (<c>PUT scanners/null/agent-groups/{group_id}/agents/{agent_id}</c>).</summary>
	/// <param name="groupId">The group ID.</param>
	/// <param name="agentId">The agent ID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A task that completes when the agent is added.</returns>
	[Put("scanners/null/agent-groups/{groupId}/agents/{agentId}")]
	Task AddAgentAsync(int groupId, int agentId, CancellationToken cancellationToken);

	/// <summary>Removes an agent from a group (<c>DELETE scanners/null/agent-groups/{group_id}/agents/{agent_id}</c>).</summary>
	/// <param name="groupId">The group ID.</param>
	/// <param name="agentId">The agent ID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A task that completes when the agent is removed.</returns>
	[Delete("scanners/null/agent-groups/{groupId}/agents/{agentId}")]
	Task RemoveAgentAsync(int groupId, int agentId, CancellationToken cancellationToken);
}
