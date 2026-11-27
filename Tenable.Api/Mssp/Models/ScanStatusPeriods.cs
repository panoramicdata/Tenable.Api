using System.Text.Json.Serialization;

namespace Tenable.Api.Mssp.Models;

/// <summary>Scan counts over several periods.</summary>
public sealed class ScanStatusPeriods
{
	/// <summary>Every scan (<c>days_all</c>).</summary>
	[JsonPropertyName("days_all")]
	public ScanStatusCount? AllTime { get; init; }

	/// <summary>The last 7 days (<c>days7</c>).</summary>
	[JsonPropertyName("days7")]
	public ScanStatusCount? Days7 { get; init; }

	/// <summary>The last 30 days (<c>days30</c>).</summary>
	[JsonPropertyName("days30")]
	public ScanStatusCount? Days30 { get; init; }

	/// <summary>The last 90 days (<c>days90</c>).</summary>
	[JsonPropertyName("days90")]
	public ScanStatusCount? Days90 { get; init; }

	/// <summary>The last 180 days (<c>days180</c>).</summary>
	[JsonPropertyName("days180")]
	public ScanStatusCount? Days180 { get; init; }

	/// <summary>The last 365 days (<c>days365</c>).</summary>
	[JsonPropertyName("days365")]
	public ScanStatusCount? Days365 { get; init; }
}
