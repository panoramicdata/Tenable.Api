using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Scanners;

/// <summary>A scanner setting that can be changed remotely, with a settings directive.</summary>
public sealed class RemoteSetting
{
	/// <summary>The display name (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The setting's key (<c>setting</c>), such as <c>backend_log_level</c>.</summary>
	[JsonPropertyName("setting")]
	public string? Setting { get; init; }

	/// <summary>The input type (<c>type</c>), such as <c>select</c>.</summary>
	[JsonPropertyName("type")]
	public string? Type { get; init; }

	/// <summary>What the setting does (<c>description</c>).</summary>
	[JsonPropertyName("description")]
	public string? Description { get; init; }

	/// <summary>Whether changing it reloads the scanner backend (<c>backend_reload</c>).</summary>
	[JsonPropertyName("backend_reload")]
	public bool? BackendReload { get; init; }

	/// <summary>The setting's status (<c>status</c>).</summary>
	[JsonPropertyName("status")]
	public string? Status { get; init; }

	/// <summary>The current value (<c>value</c>).</summary>
	[JsonPropertyName("value")]
	public string? Value { get; init; }

	/// <summary>The default value (<c>default</c>).</summary>
	[JsonPropertyName("default")]
	public string? Default { get; init; }

	/// <summary>The values allowed (<c>allowable_values</c>).</summary>
	[JsonPropertyName("allowable_values")]
	public IReadOnlyList<RemoteSettingValue> AllowableValues { get; init; } = [];

	/// <summary>The smallest value allowed (<c>min</c>), for a number.</summary>
	[JsonPropertyName("min")]
	public int? Min { get; init; }
}
