using System.Text.Json.Serialization;

namespace Tenable.Api.WebAppScanning.Models;

/// <summary>A Web App Scanning plugin, as listed.</summary>
public class WasPluginSummary
{
	/// <summary>The plugin ID (<c>plugin_id</c>).</summary>
	[JsonPropertyName("plugin_id")]
	public int? PluginId { get; init; }

	/// <summary>The name (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The plugin family (<c>family</c>).</summary>
	[JsonPropertyName("family")]
	public string? Family { get; init; }

	/// <summary>The scan templates that include the plugin, such as <c>api</c> (<c>policy</c>).</summary>
	[JsonPropertyName("policy")]
	public IReadOnlyList<string> Policy { get; init; } = [];
}
