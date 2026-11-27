using System.Text.Json.Serialization;

namespace Tenable.Api.WebAppScanning.Models;

/// <summary>One sort key of a Web App Scanning list.</summary>
public sealed class WasSort
{
	/// <summary>The property sorted by (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The direction, <c>asc</c> or <c>desc</c> (<c>order</c>).</summary>
	[JsonPropertyName("order")]
	public string? Order { get; init; }
}
