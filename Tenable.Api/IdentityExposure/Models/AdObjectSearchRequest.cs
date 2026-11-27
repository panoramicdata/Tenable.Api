using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>Filters the AD objects a checker flags as deviant (<c>POST api/profiles/{profileId}/checkers/{checkerId}/ad-objects/search</c>).</summary>
public sealed class AdObjectSearchRequest
{
	/// <summary>The query expression that filters the AD objects. An expression is an <c>AND</c> or <c>OR</c> operator that holds a list of conditions, each pairing an attribute name with a value, such as <c>{"AND": [{"cn": "admin"}]}</c>. A single condition can also stand alone. A condition matches attribute values that contain the specified text, regardless of case, and an unrecognized operator matches nothing. An empty object applies no filter (<c>expression</c>).</summary>
	[JsonPropertyName("expression")]
	public required SearchExpression Expression { get; init; }

	/// <summary>Filters results to AD objects in the specified directories (<c>directories</c>).</summary>
	[JsonPropertyName("directories")]
	public required IReadOnlyList<int> Directories { get; init; }

	/// <summary>Filters results to AD objects with deviances for the specified reasons (<c>reasons</c>).</summary>
	[JsonPropertyName("reasons")]
	public required IReadOnlyList<int> Reasons { get; init; }

	/// <summary>The start of the time range for the deviances to search, as an ISO timestamp (<c>dateStart</c>).</summary>
	[JsonPropertyName("dateStart")]
	public DateTimeOffset? DateStart { get; init; }

	/// <summary>The end of the time range for the deviances to search, as an ISO timestamp (<c>dateEnd</c>).</summary>
	[JsonPropertyName("dateEnd")]
	public DateTimeOffset? DateEnd { get; init; }

	/// <summary>Whether to include AD objects whose deviances are ignored (<c>showIgnored</c>).</summary>
	[JsonPropertyName("showIgnored")]
	[JsonIgnore(Condition = JsonIgnoreCondition.Never)]
	public required bool? ShowIgnored { get; init; }
}
