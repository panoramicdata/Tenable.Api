using System.Text.Json.Serialization;

namespace Tenable.Api.ExposureManagement.Models;

/// <summary>The attack techniques to export (<c>POST api/v1/export/attack-technique</c>).</summary>
public sealed class AttackTechniqueExportRequest
{
	/// <summary>The file format (<c>file_format</c>).</summary>
	[JsonPropertyName("file_format")]
	public required ExportFileFormat FileFormat { get; init; }

	/// <summary>The filter conditions (<c>filters</c>).</summary>
	[JsonPropertyName("filters")]
	public AttackPathFilter? Filters { get; init; }

	/// <summary>Only these attack techniques (<c>attack_technique_ids</c>).</summary>
	[JsonPropertyName("attack_technique_ids")]
	public IReadOnlyList<string>? AttackTechniqueIds { get; init; }

	/// <summary>The columns to include; all when omitted (<c>columns</c>).</summary>
	[JsonPropertyName("columns")]
	public IReadOnlyList<string>? Columns { get; init; }

	/// <summary>A name for the exported file (<c>file_name</c>).</summary>
	[JsonPropertyName("file_name")]
	public string? FileName { get; init; }

	/// <summary>The sort order (<c>sort</c>).</summary>
	[JsonPropertyName("sort")]
	public ExportSort? Sort { get; init; }
}
