using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Agents;

/// <summary>A setting of an agent that can be changed remotely.</summary>
public sealed class AgentRemoteSetting
{
	/// <summary>The readable name (<c>name</c>), such as <c>Nessus Agent Log Level</c>.</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The setting's API name (<c>setting</c>), such as <c>backend_log_level</c>.</summary>
	[JsonPropertyName("setting")]
	public string? Setting { get; init; }

	/// <summary>The kind of value (<c>type</c>): <c>select</c>, <c>boolean</c> or <c>integer</c>.</summary>
	[JsonPropertyName("type")]
	public string? Type { get; init; }

	/// <summary>What the setting does (<c>description</c>).</summary>
	[JsonPropertyName("description")]
	public string? Description { get; init; }

	/// <summary>The lowest value of an integer setting (<c>min</c>).</summary>
	[JsonPropertyName("min")]
	public int? Min { get; init; }

	/// <summary>The highest value of an integer setting (<c>max</c>).</summary>
	[JsonPropertyName("max")]
	public int? Max { get; init; }

	/// <summary>Whether changing the setting needs a backend reload (<c>backend_reload</c>).</summary>
	[JsonPropertyName("backend_reload")]
	public bool? BackendReload { get; init; }

	/// <summary>Whether changing the setting restarts the agent service (<c>service_restart</c>).</summary>
	[JsonPropertyName("service_restart")]
	public bool? ServiceRestart { get; init; }

	/// <summary>The current value (<c>value</c>).</summary>
	[JsonPropertyName("value")]
	public string? Value { get; init; }

	/// <summary>The default value (<c>default</c>).</summary>
	[JsonPropertyName("default")]
	public string? Default { get; init; }

	/// <summary>The values a select setting allows (<c>allowable_values</c>).</summary>
	[JsonPropertyName("allowable_values")]
	public IReadOnlyList<AgentSettingValue> AllowableValues { get; init; } = [];

	/// <summary>Whether the agent has applied the value (<c>status</c>): <c>current</c>, <c>pending</c> or <c>unknown</c>.</summary>
	[JsonPropertyName("status")]
	public string? Status { get; init; }
}
