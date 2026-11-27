using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>A widget on a dashboard.</summary>
public sealed class Widget : WidgetLayout
{
	/// <summary>The ID of the widget (<c>id</c>).</summary>
	[JsonPropertyName("id")]
	public int Id { get; init; }

	/// <summary>The ID of the dashboard that the widget belongs to (<c>dashboardId</c>).</summary>
	[JsonPropertyName("dashboardId")]
	public int? DashboardId { get; init; }
}
