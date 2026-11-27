using System.Text.Json.Serialization;

namespace Tenable.Api.ExposureManagement.Models;

/// <summary>A Cyber Exposure Score over time.</summary>
public sealed class ScoreTrendMetric
{
	/// <summary>The score and grade on each date (<c>ces_trend</c>).</summary>
	[JsonPropertyName("ces_trend")]
	public IReadOnlyList<CesGradeTrendPoint> CesTrend { get; init; } = [];

	/// <summary>The target score (<c>target_score</c>).</summary>
	[JsonPropertyName("target_score")]
	public int? TargetScore { get; init; }

	/// <summary>The events that changed the score (<c>events</c>).</summary>
	[JsonPropertyName("events")]
	public IReadOnlyList<ScoreEvent> Events { get; init; } = [];
}
