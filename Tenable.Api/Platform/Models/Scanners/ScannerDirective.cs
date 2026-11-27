using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Scanners;

/// <summary>An instruction for a scanner: restart, or change settings (<c>POST scanners/{scanner_uuid}/directives</c>).</summary>
public sealed class ScannerDirective
{
	/// <summary>The kind of instruction (<c>type</c>).</summary>
	[JsonPropertyName("type")]
	public required ScannerDirectiveType Type { get; init; }

	/// <summary>The restart options or the settings to change (<c>options</c>).</summary>
	[JsonPropertyName("options")]
	public ScannerDirectiveOptions? Options { get; init; }
}
