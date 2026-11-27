using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Queries;

/// <summary>
/// A Platform filter: conditions that must all match (<see cref="And"/>) or of which one must match (<see cref="Or"/>).
/// Recast rules and dynamic tag values select assets and findings with it.
/// </summary>
public sealed class ConditionGroup
{
	/// <summary>Conditions that must all match (<c>and</c>).</summary>
	[JsonPropertyName("and")]
	public IReadOnlyList<Condition>? And { get; init; }

	/// <summary>Conditions of which one must match (<c>or</c>).</summary>
	[JsonPropertyName("or")]
	public IReadOnlyList<Condition>? Or { get; init; }
}
