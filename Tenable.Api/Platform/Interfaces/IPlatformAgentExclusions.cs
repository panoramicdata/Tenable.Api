using Refit;
using Tenable.Api.Platform.Models.Agents;

namespace Tenable.Api.Platform.Interfaces;

/// <summary>Agent exclusions: schedules during which agents do not scan (<c>scanners/null/agents/exclusions</c>).</summary>
/// <remarks>Requires the Scan Manager [40] user role (reads: or the <c>VM.VM_SENSOR.VM_AGENT.READ</c> privilege).</remarks>
public interface IPlatformAgentExclusions
{
	/// <summary>Lists the agent exclusions (<c>GET scanners/null/agents/exclusions</c>).</summary>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The exclusions.</returns>
	[Get("scanners/null/agents/exclusions")]
	Task<AgentExclusionList> ListAsync(CancellationToken cancellationToken);

	/// <summary>Creates an agent exclusion (<c>POST scanners/null/agents/exclusions</c>).</summary>
	/// <param name="request">The exclusion.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The created exclusion.</returns>
	[Post("scanners/null/agents/exclusions")]
	Task<AgentExclusion> CreateAsync([Body] AgentExclusionRequest request, CancellationToken cancellationToken);

	/// <summary>Gets an agent exclusion (<c>GET scanners/null/agents/exclusions/{exclusion_id}</c>).</summary>
	/// <param name="exclusionId">The exclusion ID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The exclusion.</returns>
	[Get("scanners/null/agents/exclusions/{exclusionId}")]
	Task<AgentExclusion> GetAsync(int exclusionId, CancellationToken cancellationToken);

	/// <summary>Updates an agent exclusion (<c>PUT scanners/null/agents/exclusions/{exclusion_id}</c>).</summary>
	/// <param name="exclusionId">The exclusion ID.</param>
	/// <param name="request">The new values; Tenable requires only the schedule here, but the name is sent too.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The updated exclusion.</returns>
	/// <remarks>The definition requires only <c>schedule</c> on update; this client also sends the required name, which Tenable accepts on create.</remarks>
	[Put("scanners/null/agents/exclusions/{exclusionId}")]
	Task<AgentExclusion> UpdateAsync(int exclusionId, [Body] AgentExclusionRequest request, CancellationToken cancellationToken);

	/// <summary>Deletes an agent exclusion (<c>DELETE scanners/null/agents/exclusions/{exclusion_id}</c>).</summary>
	/// <param name="exclusionId">The exclusion ID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A task that completes when the exclusion is deleted.</returns>
	[Delete("scanners/null/agents/exclusions/{exclusionId}")]
	Task DeleteAsync(int exclusionId, CancellationToken cancellationToken);
}
