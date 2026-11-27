using System.Text.Json.Serialization;

namespace Tenable.Api.ExposureManagement.Models;

/// <summary>When a connector sync ran.</summary>
public sealed class ConnectorSyncTimestamp
{
	/// <summary>When the sync started (<c>start</c>).</summary>
	[JsonPropertyName("start")]
	public DateTimeOffset? Start { get; init; }

	/// <summary>When the sync ended (<c>end</c>).</summary>
	[JsonPropertyName("end")]
	public DateTimeOffset? End { get; init; }

	/// <summary>How long the sync took, in milliseconds (<c>duration_ms</c>).</summary>
	[JsonPropertyName("duration_ms")]
	public long? DurationMs { get; init; }
}
