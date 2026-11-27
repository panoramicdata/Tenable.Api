using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>Selects the deviances of an event by checker and reason (<c>POST .../events/{eventId}/deviances</c>).</summary>
public sealed class DevianceEventSearchRequest
{
	/// <summary>Filters results to deviances from the specified checkers (<c>checkers</c>).</summary>
	[JsonPropertyName("checkers")]
	public required IReadOnlyList<int> Checkers { get; init; }

	/// <summary>Filters results to deviances for the specified reasons (<c>reasons</c>).</summary>
	[JsonPropertyName("reasons")]
	public required IReadOnlyList<int> Reasons { get; init; }
}
