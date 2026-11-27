using System.Text.Json.Serialization;

namespace Tenable.Api.WebAppScanning.Models;

/// <summary>The progress of creating, updating or upserting a scan configuration.</summary>
public sealed class WasConfigTrackingStatus
{
	/// <summary><c>processing</c>, <c>completed</c> or <c>failed</c> (<c>tracking_status</c>).</summary>
	[JsonPropertyName("tracking_status")]
	public string? TrackingStatus { get; init; }
}
