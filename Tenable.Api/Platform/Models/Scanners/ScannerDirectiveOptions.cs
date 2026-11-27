using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Scanners;

/// <summary>
/// The options of a scanner directive: <see cref="Hard"/> and <see cref="Idle"/> for a restart, <see cref="Settings"/> for a
/// settings change.
/// </summary>
public sealed class ScannerDirectiveOptions
{
	/// <summary>Whether to restart the whole scanner rather than just its service (<c>hard</c>).</summary>
	[JsonPropertyName("hard")]
	public bool? Hard { get; init; }

	/// <summary>Whether to wait until the scanner is idle (<c>idle</c>).</summary>
	[JsonPropertyName("idle")]
	public bool? Idle { get; init; }

	/// <summary>The settings to change (<c>settings</c>).</summary>
	[JsonPropertyName("settings")]
	public IReadOnlyList<ScannerDirectiveSetting>? Settings { get; init; }
}
