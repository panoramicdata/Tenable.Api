using System.Text.Json;
using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>A data series of a widget.</summary>
public sealed class WidgetSeries
{
	/// <summary>The data that the series displays (<c>dataOptions</c>).</summary>
	[JsonPropertyName("dataOptions")]
	public JsonElement? DataOptions { get; init; }

	/// <summary>The display settings for the series (<c>displayOptions</c>).</summary>
	[JsonPropertyName("displayOptions")]
	public WidgetDisplayOptions? DisplayOptions { get; init; }
}
