using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.SensorProfiles;

/// <summary>An agent module's settings in a sensor profile.</summary>
public sealed class SensorProfileModule
{
	/// <summary>Whether the module is on (<c>enabled</c>).</summary>
	[JsonPropertyName("enabled")]
	public bool? Enabled { get; init; }

	/// <summary>The module's settings (<c>settings</c>), for <c>com.tenable.nessus_agent</c>.</summary>
	[JsonPropertyName("settings")]
	public IReadOnlyList<SensorProfileSetting>? Settings { get; init; }

	/// <summary>The agent port (<c>open_agent_port</c>), for <c>com.tenable.agent_identifier_service</c>.</summary>
	[JsonPropertyName("open_agent_port")]
	public int? OpenAgentPort { get; init; }

	/// <summary>How often the base inventory runs (<c>base_inventory_freq</c>), for <c>com.tenable.fredi_module</c>.</summary>
	[JsonPropertyName("base_inventory_freq")]
	public int? BaseInventoryFreq { get; init; }
}
