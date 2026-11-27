using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Agents;

/// <summary>The kind of instruction sent to agents.</summary>
public enum AgentDirectiveType
{
	/// <summary>A value this library does not know.</summary>
	Unknown = 0,

	/// <summary>Restart the agent (<c>restart</c>).</summary>
	[JsonStringEnumMemberName("restart")]
	Restart,

	/// <summary>Change the agent's local settings (<c>settings</c>).</summary>
	[JsonStringEnumMemberName("settings")]
	Settings
}
