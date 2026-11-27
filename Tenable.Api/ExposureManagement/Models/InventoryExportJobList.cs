using System.Text.Json.Serialization;

namespace Tenable.Api.ExposureManagement.Models;

/// <summary>The inventory export jobs of the last 3 days.</summary>
public sealed class InventoryExportJobList
{
	/// <summary>The jobs, most recently refreshed first (<c>exports</c>).</summary>
	[JsonPropertyName("exports")]
	public IReadOnlyList<InventoryExportJob> Exports { get; init; } = [];
}
