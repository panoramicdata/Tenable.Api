using System.Text.Json.Serialization;

namespace Tenable.Api.WebAppScanning.Models;

/// <summary>A daily time range, on a 24-hour clock.</summary>
public sealed class WasTimeRange
{
	/// <summary>When the range starts, such as <c>22:00</c> (<c>start</c>).</summary>
	[JsonPropertyName("start")]
	public string? Start { get; init; }

	/// <summary>When the range ends (<c>end</c>).</summary>
	[JsonPropertyName("end")]
	public string? End { get; init; }
}
