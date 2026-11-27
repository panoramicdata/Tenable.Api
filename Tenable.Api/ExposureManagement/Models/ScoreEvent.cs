using System.Text.Json.Serialization;

namespace Tenable.Api.ExposureManagement.Models;

/// <summary>An event that changed a Cyber Exposure Score.</summary>
public sealed class ScoreEvent
{
	/// <summary>When the event happened (<c>timestamp</c>).</summary>
	[JsonPropertyName("timestamp")]
	public DateTimeOffset? Timestamp { get; init; }

	/// <summary>A description (<c>description</c>).</summary>
	[JsonPropertyName("description")]
	public string? Description { get; init; }

	/// <summary>A summary (<c>executive_summary</c>).</summary>
	[JsonPropertyName("executive_summary")]
	public string? ExecutiveSummary { get; init; }

	/// <summary>The details (<c>event_detail</c>).</summary>
	[JsonPropertyName("event_detail")]
	public IReadOnlyList<ScoreEventDetail> Details { get; init; } = [];
}
