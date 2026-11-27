using System.Text.Json.Serialization;

namespace Tenable.Api.ExposureManagement.Models;

/// <summary>The nodes and segments of an attack path.</summary>
public sealed class AttackGraphPath
{
	/// <summary>The starting node (<c>start</c>).</summary>
	[JsonPropertyName("start")]
	public AttackGraphNode? Start { get; init; }

	/// <summary>The ending node (<c>end</c>).</summary>
	[JsonPropertyName("end")]
	public AttackGraphNode? End { get; init; }

	/// <summary>The segments of the path (<c>segments</c>).</summary>
	[JsonPropertyName("segments")]
	public IReadOnlyList<AttackGraphSegment> Segments { get; init; } = [];
}
