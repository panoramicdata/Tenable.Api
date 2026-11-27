using System.Text.Json;
using System.Text.Json.Serialization;

namespace Tenable.Api.WebAppScanning.Models;

/// <summary>The settings of a Web App Scanning scan configuration or template.</summary>
/// <remarks>
/// Tenable's definition documents slightly different shapes for writing and reading: requests send the session token
/// as <see cref="TokenType"/> and <see cref="TokenName"/> and the Selenium settings as <see cref="Chrome"/> with
/// <c>finish_wait</c>-style names, while responses use <see cref="Session"/> and <see cref="ChromeScript"/>, and
/// <see cref="Remediation"/> is a boolean in requests but an object of findings in responses. Every shape is modelled.
/// </remarks>
public sealed class WasScanSettings
{
	/// <summary>The description (<c>description</c>).</summary>
	[JsonPropertyName("description")]
	public string? Description { get; init; }

	/// <summary>The longest a scan runs before it stops, as <c>HH:MM:SS</c> (<c>timeout</c>).</summary>
	[JsonPropertyName("timeout")]
	public string? Timeout { get; init; }

	/// <summary>The longest a scan may wait in the queue before it is cancelled (<c>queue_timeout</c>).</summary>
	[JsonPropertyName("queue_timeout")]
	public string? QueueTimeout { get; init; }

	/// <summary>Whether debug mode is enabled (<c>debug_mode</c>).</summary>
	[JsonPropertyName("debug_mode")]
	public bool? DebugMode { get; init; }

	/// <summary>Whether to force input (<c>input_force</c>).</summary>
	[JsonPropertyName("input_force")]
	public bool? InputForce { get; init; }

	/// <summary>Debug flags for Tenable support (<c>debug_config</c>).</summary>
	[JsonPropertyName("debug_config")]
	public JsonElement? DebugConfig { get; init; }

	/// <summary>In a request, whether this is a remediation scan; in a response, the findings it re-tests (<c>remediation</c>).</summary>
	[JsonPropertyName("remediation")]
	public JsonElement? Remediation { get; init; }

	/// <summary>The session token type in a request, <c>cookie</c> or <c>header</c> (<c>token_type</c>).</summary>
	[JsonPropertyName("token_type")]
	public string? TokenType { get; init; }

	/// <summary>The name of the session cookie or header in a request (<c>token_name</c>).</summary>
	[JsonPropertyName("token_name")]
	public string? TokenName { get; init; }

	/// <summary>The credentials for an authenticated scan (<c>credentials</c>).</summary>
	[JsonPropertyName("credentials")]
	public WasCredentialSettings? Credentials { get; init; }

	/// <summary>The URLs and files to include or exclude (<c>scope</c>).</summary>
	[JsonPropertyName("scope")]
	public WasScopeSettings? Scope { get; init; }

	/// <summary>The plugins and families to enable or disable, and the request rate (<c>plugin</c>).</summary>
	[JsonPropertyName("plugin")]
	public WasPluginSettings? Plugin { get; init; }

	/// <summary>The scanner's browser (<c>browser</c>).</summary>
	[JsonPropertyName("browser")]
	public WasBrowserSettings? Browser { get; init; }

	/// <summary>The HTTP request settings (<c>http</c>).</summary>
	[JsonPropertyName("http")]
	public WasHttpSettings? Http { get; init; }

	/// <summary>The Selenium script settings (<c>chrome</c>).</summary>
	[JsonPropertyName("chrome")]
	public WasChromeSettings? Chrome { get; init; }

	/// <summary>The Selenium script settings, as responses name them (<c>chrome_script</c>).</summary>
	[JsonPropertyName("chrome_script")]
	public WasChromeSettings? ChromeScript { get; init; }

	/// <summary>What the scanner assesses (<c>assessment</c>).</summary>
	[JsonPropertyName("assessment")]
	public WasAssessmentSettings? Assessment { get; init; }

	/// <summary>Which elements the scanner audits (<c>audit</c>).</summary>
	[JsonPropertyName("audit")]
	public WasAuditSettings? Audit { get; init; }

	/// <summary>The session token, as responses name it (<c>session</c>).</summary>
	[JsonPropertyName("session")]
	public WasSessionSettings? Session { get; init; }
}
