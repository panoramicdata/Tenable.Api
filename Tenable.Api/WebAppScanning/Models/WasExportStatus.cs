using Tenable.Api.VulnerabilityManagement.Models;

namespace Tenable.Api.WebAppScanning.Models;

/// <summary>
/// The status of a Web App Scanning findings export and its chunks, which has the fields of a vulnerability export's
/// status.
/// </summary>
public sealed class WasExportStatus : VulnerabilityExportStatus;
