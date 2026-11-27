using System.Text.Json.Serialization;

namespace Tenable.Api.ExposureManagement.Models;

/// <summary>The filter criteria of a MITRE ATT&amp;CK heatmap export.</summary>
public sealed class MitreHeatmapFilter
{
	/// <summary>The matrix, <c>enterprise</c> or <c>ics</c> (<c>matrix</c>).</summary>
	[JsonPropertyName("matrix")]
	public string? Matrix { get; init; }

	/// <summary>Only techniques that apply to this platform (<c>platform</c>).</summary>
	[JsonPropertyName("platform")]
	public string? Platform { get; init; }

	/// <summary>Only techniques whose name contains this text (<c>query</c>).</summary>
	[JsonPropertyName("query")]
	public string? Query { get; init; }

	/// <summary>Whether to include every technique, with or without findings (<c>show_all_techniques</c>).</summary>
	[JsonPropertyName("show_all_techniques")]
	public bool? ShowAllTechniques { get; init; }

	/// <summary>Only techniques with findings of these severities (<c>severities</c>).</summary>
	[JsonPropertyName("severities")]
	public IReadOnlyList<string>? Severities { get; init; }
}
