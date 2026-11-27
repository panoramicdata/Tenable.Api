using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.AccessControl;

/// <summary>
/// The IP addresses allowed to use the Tenable Vulnerability Management API (<c>access-control/v1/api-security-settings</c>),
/// read and written whole.
/// </summary>
public sealed class ApiSecuritySettings
{
	/// <summary>
	/// The allowed IPv4 addresses, ranges and subnets, comma-separated (<c>allowed_ipv4_addresses</c>), such as
	/// <c>192.0.2.0, 198.51.100.4-198.51.100.10, 203.0.113.0/24</c>. An empty string allows every IPv4 address.
	/// </summary>
	[JsonPropertyName("allowed_ipv4_addresses")]
	public string? AllowedIpv4Addresses { get; init; }

	/// <summary>
	/// The allowed IPv6 addresses, ranges and subnets, comma-separated (<c>allowed_ipv6_addresses</c>). An empty string
	/// allows every IPv6 address.
	/// </summary>
	[JsonPropertyName("allowed_ipv6_addresses")]
	public string? AllowedIpv6Addresses { get; init; }
}
