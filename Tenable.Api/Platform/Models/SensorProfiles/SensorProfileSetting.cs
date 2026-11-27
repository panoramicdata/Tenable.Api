using System.Text.Json;
using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.SensorProfiles;

/// <summary>An agent setting and its value in a sensor profile.</summary>
public sealed class SensorProfileSetting
{
	/// <summary>The setting (<c>setting</c>), such as <c>backend_log_level</c>.</summary>
	[JsonPropertyName("setting")]
	public string? Setting { get; init; }

	/// <summary>The value (<c>value</c>): a string, number or boolean.</summary>
	[JsonPropertyName("value")]
	public JsonElement? Value { get; init; }
}
