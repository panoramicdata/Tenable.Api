using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>Filters the deviances a checker found on one AD object (<c>POST api/profiles/{profileId}/checkers/{checkerId}/ad-objects/{adObjectId}/deviances</c>).</summary>
public sealed class DevianceAdObjectSearchRequest
{
	/// <summary>The start of the time range for the deviances to return, as an ISO timestamp (<c>dateStart</c>).</summary>
	[JsonPropertyName("dateStart")]
	public DateTimeOffset? DateStart { get; init; }

	/// <summary>The end of the time range for the deviances to return, as an ISO timestamp (<c>dateEnd</c>).</summary>
	[JsonPropertyName("dateEnd")]
	public DateTimeOffset? DateEnd { get; init; }

	/// <summary>Whether to include ignored deviances (<c>showIgnored</c>).</summary>
	[JsonPropertyName("showIgnored")]
	[JsonIgnore(Condition = JsonIgnoreCondition.Never)]
	public required bool? ShowIgnored { get; init; }
}
