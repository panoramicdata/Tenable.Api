using System.Text.Json.Serialization;

namespace Tenable.Api.WebAppScanning.Models;

/// <summary>The Selenium script settings of an authenticated scan.</summary>
/// <remarks>
/// Requests name the waits <c>finish_wait</c>, <c>page_load_wait</c> and <c>command_wait</c>; responses read the
/// <c>chrome</c> settings as <c>script_finish_wait</c>, <c>script_page_load_wait</c> and <c>script_command_wait</c>.
/// </remarks>
public sealed class WasChromeSettings
{
	/// <summary>How long to wait for the script to finish, in milliseconds (<c>finish_wait</c>).</summary>
	[JsonPropertyName("finish_wait")]
	public int? FinishWait { get; init; }

	/// <summary>How long to delay page rendering, in milliseconds (<c>page_load_wait</c>).</summary>
	[JsonPropertyName("page_load_wait")]
	public int? PageLoadWait { get; init; }

	/// <summary>How long to wait after each command, in milliseconds (<c>command_wait</c>).</summary>
	[JsonPropertyName("command_wait")]
	public int? CommandWait { get; init; }

	/// <summary>How long to wait for the script to finish, in milliseconds (<c>script_finish_wait</c>).</summary>
	[JsonPropertyName("script_finish_wait")]
	public int? ScriptFinishWait { get; init; }

	/// <summary>How long to delay page rendering, in milliseconds (<c>script_page_load_wait</c>).</summary>
	[JsonPropertyName("script_page_load_wait")]
	public int? ScriptPageLoadWait { get; init; }

	/// <summary>How long to wait after each command, in milliseconds (<c>script_command_wait</c>).</summary>
	[JsonPropertyName("script_command_wait")]
	public int? ScriptCommandWait { get; init; }

	/// <summary>Whether to disable CORS and same-origin enforcement in the browser (<c>disable_web_security</c>).</summary>
	[JsonPropertyName("disable_web_security")]
	public bool? DisableWebSecurity { get; init; }
}
