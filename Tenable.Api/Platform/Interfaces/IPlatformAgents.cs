using Refit;
using Tenable.Api.Platform.Models.Agents;

namespace Tenable.Api.Platform.Interfaces;

/// <summary>Tenable Agents: listing, renaming, unlinking and instructing them (<c>scanners/null/agents</c>).</summary>
/// <remarks>
/// Requires the Scan Manager [40] user role, or the matching <c>VM.VM_SENSOR.VM_AGENT</c> privilege with a permission on
/// an agent group holding the agent.
/// </remarks>
public interface IPlatformAgents
{
	/// <summary>Gets how many agents are in safe mode, by version and platform (<c>GET agents/safe-mode-summary</c>).</summary>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The summary.</returns>
	/// <remarks>Safe mode needs agent 10.9.0 or later.</remarks>
	[Get("agents/safe-mode-summary")]
	Task<AgentSafeModeSummary> GetSafeModeSummaryAsync(CancellationToken cancellationToken);

	/// <summary>Lists the agents of an agent group (<c>GET scanners/null/agent-groups/{agent_group_id}/agents</c>).</summary>
	/// <param name="agentGroupId">The agent group ID.</param>
	/// <param name="options">Filters, wildcard search, paging and sort, or <see langword="null"/> for the first 50.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>One page of agents.</returns>
	[Get("scanners/null/agent-groups/{agentGroupId}/agents")]
	Task<AgentPage> ListByGroupAsync(int agentGroupId, [Query] AgentListOptions? options, CancellationToken cancellationToken);

	/// <summary>Lists agents (<c>GET scanners/null/agents</c>).</summary>
	/// <param name="options">Filters, wildcard search, paging and sort, or <see langword="null"/> for the first 50.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>One page of agents.</returns>
	[Get("scanners/null/agents")]
	Task<AgentPage> ListAsync([Query] AgentListOptions? options, CancellationToken cancellationToken);

	/// <summary>Gets an agent, with its remote settings and health events (<c>GET scanners/null/agents/{agent_id}</c>).</summary>
	/// <param name="agentId">The agent ID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The agent.</returns>
	[Get("scanners/null/agents/{agentId}")]
	Task<Agent> GetAsync(int agentId, CancellationToken cancellationToken);

	/// <summary>Renames an agent (<c>PATCH scanners/null/agents/{agent_id}</c>).</summary>
	/// <param name="agentId">The agent ID or UUID (the definition types this one as text, unlike the other agent operations).</param>
	/// <param name="request">The new name.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The renamed agent.</returns>
	/// <remarks>The definition types this agent ID as text (ID or UUID), unlike the other agent operations, which take a number.</remarks>
	[Patch("scanners/null/agents/{agentId}")]
	Task<Agent> RenameAsync(string agentId, [Body] AgentRenameRequest request, CancellationToken cancellationToken);

	/// <summary>Unlinks an agent (<c>DELETE scanners/null/agents/{agent_id}</c>).</summary>
	/// <param name="agentId">The agent ID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A task that completes when the agent is unlinked.</returns>
	/// <remarks>The agent stops reporting to Tenable until it is linked again.</remarks>
	[Delete("scanners/null/agents/{agentId}")]
	Task UnlinkAsync(int agentId, CancellationToken cancellationToken);

	/// <summary>Sends an instruction (restart or settings change) to one agent (<c>POST scanners/null/agents/{agent_id}/directives</c>).</summary>
	/// <param name="agentId">The agent ID.</param>
	/// <param name="directive">The instruction.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The created instruction.</returns>
	/// <remarks>Only one restart can be in progress per agent; a second one is answered with 409.</remarks>
	[Post("scanners/null/agents/{agentId}/directives")]
	Task<AgentDirectiveResult> SendDirectiveAsync(int agentId, [Body] AgentDirective directive, CancellationToken cancellationToken);
}
