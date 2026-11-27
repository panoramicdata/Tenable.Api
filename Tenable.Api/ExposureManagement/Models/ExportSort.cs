using System.Text.Json.Serialization;

namespace Tenable.Api.ExposureManagement.Models;

/// <summary>The sort order of an Exposure Management export.</summary>
public sealed class ExportSort
{
	/// <summary>The property to sort by (<c>property</c>).</summary>
	[JsonPropertyName("property")]
	public required string Property { get; init; }

	/// <summary>The direction, <c>asc</c> or <c>desc</c> (<c>direction</c>).</summary>
	[JsonPropertyName("direction")]
	public required string Direction { get; init; }
}
