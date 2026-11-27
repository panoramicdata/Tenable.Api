using System.Text.Json.Serialization;

namespace Tenable.Api.ExposureManagement.Models;

/// <summary>The MITRE ATT&amp;CK heatmap to export (<c>POST api/v1/export/mitre-heatmap</c>).</summary>
public sealed class MitreHeatmapExportRequest
{
	/// <summary>The file format; JSON exports are MITRE ATT&amp;CK Navigator layers (<c>file_format</c>).</summary>
	[JsonPropertyName("file_format")]
	public required ExportFileFormat FileFormat { get; init; }

	/// <summary>The filter criteria (<c>filter</c>).</summary>
	[JsonPropertyName("filter")]
	public MitreHeatmapFilter? Filter { get; init; }

	/// <summary>The columns to include, for CSV only (<c>columns</c>).</summary>
	[JsonPropertyName("columns")]
	public IReadOnlyList<string>? Columns { get; init; }

	/// <summary>A name for the exported file (<c>file_name</c>).</summary>
	[JsonPropertyName("file_name")]
	public string? FileName { get; init; }
}
