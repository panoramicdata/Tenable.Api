using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Scanners;

/// <summary>The scanner settings of the whole container (<c>GET scanners/config</c>, <c>PUT scanners/config</c>).</summary>
public sealed class ScannerConfiguration
{
	/// <summary>How many scanners may update their software at once (<c>concurrent_update</c>).</summary>
	[JsonPropertyName("concurrent_update")]
	public ConcurrentUpdateSettings? ConcurrentUpdate { get; init; }
}
