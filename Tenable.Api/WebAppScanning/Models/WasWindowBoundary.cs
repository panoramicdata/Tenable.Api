using System.Text.Json.Serialization;

namespace Tenable.Api.WebAppScanning.Models;

/// <summary>The day and time a schedule window starts or ends.</summary>
public sealed class WasWindowBoundary
{
	/// <summary>The day, such as <c>monday</c> (<c>day_of_week</c>).</summary>
	[JsonPropertyName("day_of_week")]
	public string? DayOfWeek { get; init; }

	/// <summary>The time, as <c>HH:mm</c> (<c>time</c>).</summary>
	[JsonPropertyName("time")]
	public string? Time { get; init; }
}
