using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.SensorProfiles;

/// <summary>
/// The configuration a sensor profile applies. Scanner profiles use the version, plugin set and update fields; agent profiles
/// also use <see cref="ImmediatePluginUpdate"/>, <see cref="Modules"/> and <see cref="Resources"/>.
/// </summary>
public sealed class SensorProfileConfig
{
	/// <summary>The software version (<c>version</c>), such as <c>10.10.1</c>.</summary>
	[JsonPropertyName("version")]
	public string? Version { get; init; }

	/// <summary>The plugin set (<c>pluginset</c>): <c>latest</c>, or one from <see cref="Interfaces.IPlatformSensorProfiles.ListFeedVersionsAsync"/>.</summary>
	[JsonPropertyName("pluginset")]
	public string? Pluginset { get; init; }

	/// <summary>Whether plugins update as soon as they are released (<c>immediate_plugin_update</c>), for agents.</summary>
	[JsonPropertyName("immediate_plugin_update")]
	public bool? ImmediatePluginUpdate { get; init; }

	/// <summary>How often, in hours, plugins update (<c>plugin_update_interval_hours</c>).</summary>
	[JsonPropertyName("plugin_update_interval_hours")]
	public int? PluginUpdateIntervalHours { get; init; }

	/// <summary>Whether software updates are off (<c>update_disabled</c>).</summary>
	[JsonPropertyName("update_disabled")]
	public bool? UpdateDisabled { get; init; }

	/// <summary>The container's public key (<c>container_public_key</c>), returned for agent profiles.</summary>
	[JsonPropertyName("container_public_key")]
	public string? ContainerPublicKey { get; init; }

	/// <summary>
	/// The agent modules (<c>modules</c>), by module name, such as <c>com.tenable.nessus_agent</c> or
	/// <c>com.tenable.fredi_module</c>.
	/// </summary>
	[JsonPropertyName("modules")]
	public IReadOnlyDictionary<string, SensorProfileModule>? Modules { get; init; }

	/// <summary>The agents' resource limits (<c>resources</c>).</summary>
	[JsonPropertyName("resources")]
	public SensorProfileResources? Resources { get; init; }
}
