using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>A query expression: conditions that must all match (<see cref="And"/>) or of which one must match (<see cref="Or"/>). Each condition pairs an attribute name with text to find, regardless of case. An empty expression applies no filter.</summary>
public sealed class SearchExpression
{
	/// <summary>conditions that must all match (<c>AND</c>).</summary>
	[JsonPropertyName("AND")]
	public IReadOnlyList<IReadOnlyDictionary<string, string>>? And { get; init; }

	/// <summary>conditions of which at least one must match (<c>OR</c>).</summary>
	[JsonPropertyName("OR")]
	public IReadOnlyList<IReadOnlyDictionary<string, string>>? Or { get; init; }
}
