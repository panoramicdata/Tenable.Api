using System.Text.Json.Serialization;

namespace Tenable.Api.WebAppScanning.Models;

/// <summary>The findings export jobs, most recent first.</summary>
public sealed class WasExportJobList
{
	/// <summary>The jobs (<c>exports</c>).</summary>
	[JsonPropertyName("exports")]
	public IReadOnlyList<WasExportJob> Exports { get; init; } = [];
}
