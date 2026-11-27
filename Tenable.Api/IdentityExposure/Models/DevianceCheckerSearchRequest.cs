using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>Filters the deviances a checker found (<c>POST api/profiles/{profileId}/checkers/{checkerId}/deviances</c>).</summary>
public sealed class DevianceCheckerSearchRequest
{
	/// <summary>The query expression that filters the deviances. An expression is an <c>AND</c> or <c>OR</c> operator that holds a list of conditions, each pairing an attribute name with a value, such as <c>{"AND": [{"cn": "admin"}]}</c>. A single condition can also stand alone. A condition matches attribute values that contain the specified text, regardless of case, and an unrecognized operator matches nothing. An empty object applies no filter (<c>expression</c>).</summary>
	[JsonPropertyName("expression")]
	public required SearchExpression Expression { get; init; }
}
