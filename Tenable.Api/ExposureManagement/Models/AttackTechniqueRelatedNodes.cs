using System.Text.Json.Serialization;

namespace Tenable.Api.ExposureManagement.Models;

/// <summary>The attack graph nodes related to an attack technique.</summary>
public sealed class AttackTechniqueRelatedNodes
{
	/// <summary>The node that causes the technique (<c>cause</c>).</summary>
	[JsonPropertyName("cause")]
	public AttackTechniqueNode? Cause { get; init; }

	/// <summary>The nodes an attacker moves from (<c>sources</c>).</summary>
	[JsonPropertyName("sources")]
	public IReadOnlyList<AttackTechniqueNode> Sources { get; init; } = [];

	/// <summary>The nodes an attacker moves to (<c>targets</c>).</summary>
	[JsonPropertyName("targets")]
	public IReadOnlyList<AttackTechniqueNode> Targets { get; init; } = [];
}
