using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Agents;

/// <summary>Whether an agent is connected and ready to scan.</summary>
public enum AgentStatus
{
	/// <summary>A value this library does not know.</summary>
	Unknown = 0,

	/// <summary>Connected recently and ready to scan (<c>on</c>).</summary>
	[JsonStringEnumMemberName("on")]
	On,

	/// <summary>Not seen recently; treat as offline (<c>off</c>).</summary>
	[JsonStringEnumMemberName("off")]
	Off,

	/// <summary>Online but still processing plugin updates (<c>init</c>).</summary>
	[JsonStringEnumMemberName("init")]
	Init
}
