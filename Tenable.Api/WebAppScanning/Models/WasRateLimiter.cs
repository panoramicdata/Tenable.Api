using System.Text.Json.Serialization;

namespace Tenable.Api.WebAppScanning.Models;

/// <summary>The rate at which a scan sends requests.</summary>
public sealed class WasRateLimiter
{
	/// <summary>The most HTTP requests per second (<c>requests_per_second</c>).</summary>
	[JsonPropertyName("requests_per_second")]
	public int? RequestsPerSecond { get; init; }

	/// <summary>Whether to slow down when the network is congested (<c>autothrottle</c>).</summary>
	[JsonPropertyName("autothrottle")]
	public bool? AutoThrottle { get; init; }

	/// <summary>How many consecutive timeouts abort the scan (<c>timeout_threshold</c>).</summary>
	[JsonPropertyName("timeout_threshold")]
	public int? TimeoutThreshold { get; init; }
}
