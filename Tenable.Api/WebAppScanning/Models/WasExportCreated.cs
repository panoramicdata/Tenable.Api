using System.Text.Json.Serialization;

namespace Tenable.Api.WebAppScanning.Models;

/// <summary>The ID of a new findings export.</summary>
public sealed class WasExportCreated
{
	/// <summary>The UUID of the export (<c>export_uuid</c>).</summary>
	[JsonPropertyName("export_uuid")]
	public string? ExportUuid { get; init; }
}
