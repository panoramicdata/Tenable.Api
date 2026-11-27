using System.Text.Json.Serialization;

namespace Tenable.Api.WebAppScanning.Models;

/// <summary>A weekly window in which scans run or pause.</summary>
public sealed class WasScheduleWindow
{
	/// <summary><c>scan</c> or <c>pause</c> (<c>type</c>).</summary>
	[JsonPropertyName("type")]
	public string? Type { get; init; }

	/// <summary>When the window starts (<c>start</c>).</summary>
	[JsonPropertyName("start")]
	public WasWindowBoundary? Start { get; init; }

	/// <summary>When the window ends (<c>end</c>).</summary>
	[JsonPropertyName("end")]
	public WasWindowBoundary? End { get; init; }
}
