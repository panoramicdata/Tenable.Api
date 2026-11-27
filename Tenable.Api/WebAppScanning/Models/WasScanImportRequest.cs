using System.Text.Json.Serialization;
using Tenable.Api.Models;

namespace Tenable.Api.WebAppScanning.Models;

/// <summary>A scan to import, sent as <c>multipart/form-data</c> (<c>POST api/v3/was/import</c>).</summary>
public sealed class WasScanImportRequest : TenableMultipartRequest
{
	/// <summary>
	/// The scan, as a JSON file previously exported from Web App Scanning (<c>Filedata</c>). Attachments and DB-format scan
	/// files cannot be imported.
	/// </summary>
	[JsonPropertyName("Filedata")]
	public required TenableFile FileData { get; init; }
}
