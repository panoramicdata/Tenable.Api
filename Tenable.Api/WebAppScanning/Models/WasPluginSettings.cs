using System.Text.Json.Serialization;

namespace Tenable.Api.WebAppScanning.Models;

/// <summary>The plugins a scan enables or disables, and its request rate.</summary>
public sealed class WasPluginSettings
{
	/// <summary><c>enable</c> or <c>disable</c> the listed plugins and families (<c>mode</c>).</summary>
	[JsonPropertyName("mode")]
	public string? Mode { get; init; }

	/// <summary>The plugin IDs (<c>ids</c>).</summary>
	[JsonPropertyName("ids")]
	public IReadOnlyList<int>? Ids { get; init; }

	/// <summary>The plugin names (<c>names</c>).</summary>
	[JsonPropertyName("names")]
	public IReadOnlyList<string>? Names { get; init; }

	/// <summary>The plugin families (<c>families</c>).</summary>
	[JsonPropertyName("families")]
	public IReadOnlyList<string>? Families { get; init; }

	/// <summary>The request rate limits (<c>rate_limiter</c>).</summary>
	[JsonPropertyName("rate_limiter")]
	public WasRateLimiter? RateLimiter { get; init; }
}
