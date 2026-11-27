using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Scanners;

/// <summary>An instruction for several scanners (<c>POST scanners/bulk/directives</c>).</summary>
public sealed class BulkScannerDirectiveRequest
{
	/// <summary>
	/// <c>"true"</c> to send the directive to every scanner (<c>all_scanners</c>). Tenable's definition types it as the text
	/// <c>"true"</c> or <c>"false"</c>, so it is sent as text.
	/// </summary>
	[JsonPropertyName("all_scanners")]
	public string? AllScanners { get; init; }

	/// <summary>The scanners' UUIDs (<c>scanners</c>), when not sending to every scanner.</summary>
	[JsonPropertyName("scanners")]
	public IReadOnlyList<string>? Scanners { get; init; }

	/// <summary>The directive (<c>directive</c>).</summary>
	[JsonPropertyName("directive")]
	public ScannerDirective? Directive { get; init; }
}
