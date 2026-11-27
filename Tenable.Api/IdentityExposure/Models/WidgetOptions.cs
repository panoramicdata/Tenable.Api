using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>What a widget shows: its chart type and data series (<c>GET</c> and <c>PUT .../widgets/{id}/options</c>).</summary>
public sealed class WidgetOptions
{
	/// <summary>The chart type of the widget (<c>type</c>).</summary>
	[JsonPropertyName("type")]
	public string? Type { get; init; }

	/// <summary>The data series that the widget displays (<c>series</c>).</summary>
	[JsonPropertyName("series")]
	public IReadOnlyList<WidgetSeries>? Series { get; init; }
}
