using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Server;

/// <summary>The product analytics configuration of the container.</summary>
public sealed class ServerAnalytics
{
	/// <summary>Whether analytics collection is enabled (<c>enabled</c>).</summary>
	[JsonPropertyName("enabled")]
	public bool? Enabled { get; init; }

	/// <summary>The analytics key (<c>key</c>).</summary>
	[JsonPropertyName("key")]
	public string? Key { get; init; }

	/// <summary>The analytics site (<c>site_id</c>).</summary>
	[JsonPropertyName("site_id")]
	public string? SiteId { get; init; }
}
