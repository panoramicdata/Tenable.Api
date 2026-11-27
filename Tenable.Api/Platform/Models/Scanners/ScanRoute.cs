using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Scanners;

/// <summary>A scan route: a host name, address or range whose scans a scanner group runs.</summary>
public sealed class ScanRoute
{
	/// <summary>The route (<c>route</c>), such as <c>example.com</c> or <c>192.0.2.0/24</c>.</summary>
	[JsonPropertyName("route")]
	public string? Route { get; init; }
}
