using System.Text.Json.Serialization;

namespace Tenable.Api.ExposureManagement.Models;

/// <summary>How Exposure Management search results are sorted.</summary>
public sealed class ExposureSort
{
	/// <summary>The property sorted by (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The direction, <c>asc</c> or <c>desc</c> (<c>order</c>).</summary>
	[JsonPropertyName("order")]
	public string? Order { get; init; }
}
