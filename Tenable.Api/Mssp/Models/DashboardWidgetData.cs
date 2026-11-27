using System.Text.Json.Serialization;

namespace Tenable.Api.Mssp.Models;

/// <summary>The data of an MSSP dashboard widget; only the requested widget's property is set.</summary>
public sealed class DashboardWidgetData
{
	/// <summary>The customer licensing data (<c>customer_licensing_data</c>).</summary>
	[JsonPropertyName("customer_licensing_data")]
	public CustomerLicensingData? CustomerLicensingData { get; init; }

	/// <summary>The scan results of each child container (<c>scan_results</c>).</summary>
	[JsonPropertyName("scan_results")]
	public IReadOnlyList<ChildScanResults> ScanResults { get; init; } = [];
}
