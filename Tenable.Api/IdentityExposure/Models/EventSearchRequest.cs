using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>Filters the events of a security profile (<c>POST api/events/search</c>).</summary>
public sealed class EventSearchRequest
{
	/// <summary>The query expression that filters the events. An expression is an <c>AND</c> or <c>OR</c> operator that holds a list of conditions, each pairing an attribute name with a value, such as <c>{"AND": [{"cn": "admin"}]}</c>. A single condition can also stand alone. A condition matches attribute values that contain the specified text, regardless of case, and an unrecognized operator matches nothing. An empty object applies no filter (<c>expression</c>).</summary>
	[JsonPropertyName("expression")]
	public required SearchExpression Expression { get; init; }

	/// <summary>How to sort the events (<c>order</c>).</summary>
	[JsonPropertyName("order")]
	public EventSearchOrder? Order { get; init; }

	/// <summary>The ID of the security profile to search events for (<c>profileId</c>).</summary>
	[JsonPropertyName("profileId")]
	public required int ProfileId { get; init; }

	/// <summary>The IDs of the directories to search (<c>directoryIds</c>).</summary>
	[JsonPropertyName("directoryIds")]
	public required IReadOnlyList<int> DirectoryIds { get; init; }

	/// <summary>Returns events that occurred on or after the specified date and time, as an ISO timestamp (<c>dateStart</c>).</summary>
	[JsonPropertyName("dateStart")]
	public required DateTimeOffset? DateStart { get; init; }

	/// <summary>Returns events that occurred on or before the specified date and time, as an ISO timestamp (<c>dateEnd</c>).</summary>
	[JsonPropertyName("dateEnd")]
	public required DateTimeOffset? DateEnd { get; init; }
}
