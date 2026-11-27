using System.Text.Json.Serialization;

namespace Tenable.Api.ExposureManagement.Models;

/// <summary>One stage of a connector sync.</summary>
public sealed class ConnectorSyncStage
{
	/// <summary>The name of the stage (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The state, such as <c>SUCCEEDED</c> (<c>status</c>).</summary>
	[JsonPropertyName("status")]
	public string? Status { get; init; }

	/// <summary>When the stage started (<c>start_timestamp</c>).</summary>
	[JsonPropertyName("start_timestamp")]
	public DateTimeOffset? StartTimestamp { get; init; }

	/// <summary>When the stage ended (<c>end_timestamp</c>).</summary>
	[JsonPropertyName("end_timestamp")]
	public DateTimeOffset? EndTimestamp { get; init; }

	/// <summary>How long the stage took, in milliseconds (<c>duration_ms</c>).</summary>
	[JsonPropertyName("duration_ms")]
	public long? DurationMs { get; init; }

	/// <summary>Whether the stage involved an external system (<c>external</c>).</summary>
	[JsonPropertyName("external")]
	public bool? External { get; init; }
}
