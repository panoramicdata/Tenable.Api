using System.Text.Json.Serialization;

namespace Tenable.Api.ExposureManagement.Models;

/// <summary>One entry of a connector sync log.</summary>
public sealed class ConnectorSyncLogEntry
{
	/// <summary>When the entry was written (<c>timestamp</c>).</summary>
	[JsonPropertyName("timestamp")]
	public DateTimeOffset? Timestamp { get; init; }

	/// <summary>The level: <c>INFO</c>, <c>WARNING</c> or <c>ERROR</c> (<c>level</c>).</summary>
	[JsonPropertyName("level")]
	public string? Level { get; init; }

	/// <summary>The category: <c>REGULAR</c>, <c>DETAILED</c> or <c>INTERNAL</c> (<c>type</c>).</summary>
	[JsonPropertyName("type")]
	public string? Type { get; init; }

	/// <summary>The full text (<c>text</c>).</summary>
	[JsonPropertyName("text")]
	public string? Text { get; init; }

	/// <summary>A condensed version of the text (<c>summarized_text</c>).</summary>
	[JsonPropertyName("summarized_text")]
	public string? SummarizedText { get; init; }
}
