using System.Text.Json.Serialization;

namespace Tenable.Api.ExposureManagement.Models;

/// <summary>The ID of a new Exposure Management export.</summary>
public sealed class ExportCreated
{
	/// <summary>The UUID of the export; use it to check its status and download it (<c>export_id</c>).</summary>
	[JsonPropertyName("export_id")]
	public Guid? ExportId { get; init; }
}
