using System.Text.Json.Serialization;

namespace Tenable.Api.WebAppScanning.Models;

/// <summary>A Tenable-provided Web App Scanning template.</summary>
public sealed class WasTemplate
{
	/// <summary>The UUID of the template (<c>template_id</c>).</summary>
	[JsonPropertyName("template_id")]
	public Guid? TemplateId { get; init; }

	/// <summary>The name (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The description (<c>description</c>).</summary>
	[JsonPropertyName("description")]
	public string? Description { get; init; }

	/// <summary>Whether users can change the plugins: <c>locked</c> or <c>open</c> (<c>plugin_state</c>).</summary>
	[JsonPropertyName("plugin_state")]
	public string? PluginState { get; init; }

	/// <summary>The scanner types that can run it, such as <c>cloud_group</c> (<c>scanner_types</c>).</summary>
	[JsonPropertyName("scanner_types")]
	public IReadOnlyList<string> ScannerTypes { get; init; } = [];

	/// <summary>The default scan settings (<c>settings</c>).</summary>
	[JsonPropertyName("settings")]
	public WasScanSettings? Settings { get; init; }

	/// <summary>The plugins available to the template (<c>plugins</c>).</summary>
	[JsonPropertyName("plugins")]
	public IReadOnlyList<WasPluginSummary> Plugins { get; init; } = [];
}
