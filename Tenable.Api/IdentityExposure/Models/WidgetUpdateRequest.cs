using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>Moves, resizes or renames a widget (<c>PATCH api/dashboards/{dashboardId}/widgets/{id}</c>); <see langword="null"/> properties are left unchanged.</summary>
public sealed class WidgetUpdateRequest : WidgetLayout
{
	/// <summary>The ID of the widget (<c>id</c>).</summary>
	[JsonPropertyName("id")]
	public int? Id { get; init; }
}
