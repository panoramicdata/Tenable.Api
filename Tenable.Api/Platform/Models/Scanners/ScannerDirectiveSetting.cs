using System.Text.Json;
using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Scanners;

/// <summary>A remote setting and its new value.</summary>
public sealed class ScannerDirectiveSetting
{
	/// <summary>The setting (<c>setting</c>), such as <c>backend_log_level</c>, <c>auto_update</c> or <c>auto_update_delay</c>.</summary>
	[JsonPropertyName("setting")]
	public string? Setting { get; init; }

	/// <summary>The value (<c>value</c>): a string, or a number such as an update delay in hours.</summary>
	[JsonPropertyName("value")]
	public JsonElement? Value { get; init; }
}
