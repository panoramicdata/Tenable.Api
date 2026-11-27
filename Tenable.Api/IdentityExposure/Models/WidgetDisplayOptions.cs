using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>How a widget series is displayed.</summary>
public sealed class WidgetDisplayOptions
{
	/// <summary>The label of the series, or <see langword="null"/> (<c>label</c>).</summary>
	[JsonPropertyName("label")]
	public string? Label { get; init; }
}
