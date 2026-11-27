using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>The sort order of an event search.</summary>
public sealed class EventSearchOrder
{
	/// <summary>The property to sort the events by (<c>column</c>).</summary>
	[JsonPropertyName("column")]
	public string? Column { get; init; }

	/// <summary>The sort direction (<c>direction</c>).</summary>
	[JsonPropertyName("direction")]
	public SortDirection? Direction { get; init; }
}
