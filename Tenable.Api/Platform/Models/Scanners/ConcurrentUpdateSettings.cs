using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Scanners;

/// <summary>The limit on scanners updating their software at the same time.</summary>
public sealed class ConcurrentUpdateSettings
{
	/// <summary>Whether the limit applies (<c>enabled</c>).</summary>
	[JsonPropertyName("enabled")]
	public bool? Enabled { get; init; }

	/// <summary>The most scanners that may update at once (<c>max_concurrent_update</c>).</summary>
	[JsonPropertyName("max_concurrent_update")]
	public int? MaxConcurrentUpdate { get; init; }
}
