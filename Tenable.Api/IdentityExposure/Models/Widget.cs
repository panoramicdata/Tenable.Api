using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>A widget on a dashboard.</summary>
public sealed class Widget
{
	/// <summary>The ID of the widget (<c>id</c>).</summary>
	[JsonPropertyName("id")]
	public int Id { get; init; }

	/// <summary>The horizontal position of the widget on the dashboard grid (<c>posX</c>).</summary>
	[JsonPropertyName("posX")]
	public int? PosX { get; init; }

	/// <summary>The vertical position of the widget on the dashboard grid (<c>posY</c>).</summary>
	[JsonPropertyName("posY")]
	public int? PosY { get; init; }

	/// <summary>The width of the widget, in dashboard grid columns (<c>width</c>).</summary>
	[JsonPropertyName("width")]
	public int? Width { get; init; }

	/// <summary>The height of the widget, in dashboard grid rows (<c>height</c>).</summary>
	[JsonPropertyName("height")]
	public int? Height { get; init; }

	/// <summary>The ID of the dashboard that the widget belongs to (<c>dashboardId</c>).</summary>
	[JsonPropertyName("dashboardId")]
	public int? DashboardId { get; init; }

	/// <summary>The title of the widget (<c>title</c>).</summary>
	[JsonPropertyName("title")]
	public string? Title { get; init; }
}
