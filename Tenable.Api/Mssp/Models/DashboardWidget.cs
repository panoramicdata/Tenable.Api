using System.Text.Json.Serialization;

namespace Tenable.Api.Mssp.Models;

/// <summary>An MSSP dashboard widget.</summary>
public enum DashboardWidget
{
	/// <summary>A value this library does not know.</summary>
	Unknown = 0,

	/// <summary>Customer licensing data (<c>customer_licensing_data</c>).</summary>
	[JsonStringEnumMemberName("customer_licensing_data")]
	CustomerLicensingData,

	/// <summary>Scan results of each child container (<c>scan_results</c>).</summary>
	[JsonStringEnumMemberName("scan_results")]
	ScanResults
}
