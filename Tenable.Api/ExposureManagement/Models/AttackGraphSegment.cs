using System.Text.Json.Serialization;

namespace Tenable.Api.ExposureManagement.Models;

/// <summary>One segment of an attack path: two nodes and the relationship between them.</summary>
public sealed class AttackGraphSegment
{
	/// <summary>The starting node (<c>start</c>).</summary>
	[JsonPropertyName("start")]
	public AttackGraphNode? Start { get; init; }

	/// <summary>The ending node (<c>end</c>).</summary>
	[JsonPropertyName("end")]
	public AttackGraphNode? End { get; init; }

	/// <summary>The relationship between the nodes (<c>relationship</c>).</summary>
	[JsonPropertyName("relationship")]
	public AttackGraphRelationship? Relationship { get; init; }
}
