using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>A widget to add to a dashboard (<c>POST api/dashboards/{dashboardId}/widgets</c>).</summary>
public sealed class WidgetCreateRequest
{
	/// <summary>The horizontal position of the widget on the dashboard grid (<c>posX</c>).</summary>
	[JsonPropertyName("posX")]
	public required int PosX { get; init; }

	/// <summary>The vertical position of the widget on the dashboard grid (<c>posY</c>).</summary>
	[JsonPropertyName("posY")]
	public required int PosY { get; init; }

	/// <summary>The width of the widget, in dashboard grid columns (<c>width</c>).</summary>
	[JsonPropertyName("width")]
	public required int Width { get; init; }

	/// <summary>The height of the widget, in dashboard grid rows (<c>height</c>).</summary>
	[JsonPropertyName("height")]
	public required int Height { get; init; }

	/// <summary>The title of the widget (<c>title</c>).</summary>
	[JsonPropertyName("title")]
	public required string Title { get; init; }
}
