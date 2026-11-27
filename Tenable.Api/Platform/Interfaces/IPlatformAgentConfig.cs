using Refit;
using Tenable.Api.Platform.Models.Agents;

namespace Tenable.Api.Platform.Interfaces;

/// <summary>The global agent settings: auto-unlinking, software updates and concurrent updates (<c>scanners/null/agents/config</c>).</summary>
public interface IPlatformAgentConfig
{
	/// <summary>Gets the global agent settings (<c>GET scanners/null/agents/config</c>).</summary>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The settings.</returns>
	/// <remarks>Requires the Scan Manager [40] user role or the <c>VM.VM_SENSOR.VM_AGENT.READ</c> privilege.</remarks>
	[Get("scanners/null/agents/config")]
	Task<AgentConfig> GetAsync(CancellationToken cancellationToken);

	/// <summary>Updates the global agent settings (<c>PUT scanners/null/agents/config</c>).</summary>
	/// <param name="config">The settings to change; <see langword="null"/> properties keep their values.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The settings after the change.</returns>
	/// <remarks>Requires the Scan Manager [40] user role. Applies to every agent in the container.</remarks>
	[Put("scanners/null/agents/config")]
	Task<AgentConfig> UpdateAsync([Body] AgentConfig config, CancellationToken cancellationToken);
}
