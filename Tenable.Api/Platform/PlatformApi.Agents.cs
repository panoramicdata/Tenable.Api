using Tenable.Api.Platform.Interfaces;

namespace Tenable.Api.Platform;

public sealed partial class PlatformApi
{
	/// <summary>Tenable Agents: listing, renaming, unlinking and instructing them.</summary>
	public IPlatformAgents Agents => field ??= Client.For<IPlatformAgents>();

	/// <summary>Agent groups and their members.</summary>
	public IPlatformAgentGroups AgentGroups => field ??= Client.For<IPlatformAgentGroups>();

	/// <summary>The global agent settings.</summary>
	public IPlatformAgentConfig AgentConfig => field ??= Client.For<IPlatformAgentConfig>();

	/// <summary>Agent exclusions: schedules during which agents do not scan.</summary>
	public IPlatformAgentExclusions AgentExclusions => field ??= Client.For<IPlatformAgentExclusions>();

	/// <summary>Asynchronous bulk agent tasks.</summary>
	public IPlatformAgentTasks AgentTasks => field ??= Client.For<IPlatformAgentTasks>();
}
